using System;
using System.Collections.Generic;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Etrx.Core.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261117094842_AddIdentityAndJwt")]
    partial class AddIdentityAndJwt
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.29")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Contest", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("City")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("city");

                    b.Property<int>("ContestId")
                        .HasColumnType("integer")
                        .HasColumnName("contest_id");

                    b.Property<string>("Country")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("country");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("description");

                    b.Property<int>("Difficulty")
                        .HasColumnType("integer")
                        .HasColumnName("difficulty");

                    b.Property<string>("Division")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("division");

                    b.Property<int>("DurationSeconds")
                        .HasColumnType("integer")
                        .HasColumnName("duration_seconds");

                    b.Property<bool>("Frozen")
                        .HasColumnType("boolean")
                        .HasColumnName("frozen");

                    b.Property<bool>("Gym")
                        .HasColumnType("boolean")
                        .HasColumnName("gym");

                    b.Property<string>("IcpcRegion")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("icpc_region");

                    b.Property<bool>("IsContestLoaded")
                        .HasColumnType("boolean")
                        .HasColumnName("is_contest_loaded");

                    b.Property<string>("Kind")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("kind");

                    b.Property<string>("Phase")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("phase");

                    b.Property<string>("PreparedBy")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("prepared_by");

                    b.Property<long>("RelativeTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("relative_time_seconds");

                    b.Property<string>("Season")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("season");

                    b.Property<string>("Source")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("source");

                    b.Property<long>("StartTime")
                        .HasColumnType("bigint")
                        .HasColumnName("start_time");

                    b.Property<int>("SyncAttempts")
                        .HasColumnType("integer")
                        .HasColumnName("sync_attempts");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("type");

                    b.Property<string>("WebsiteUrl")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("website_url");

                    b.HasKey("Id")
                        .HasName("pk_contests");

                    b.HasIndex("ContestId")
                        .IsUnique()
                        .HasDatabaseName("ix_contests_contest_id");

                    b.ToTable("contests", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.ContestTranslation", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<Guid>("ContestId")
                        .HasColumnType("uuid")
                        .HasColumnName("contest_id");

                    b.Property<string>("LanguageCode")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("language_code");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("name");

                    b.HasKey("Id")
                        .HasName("pk_contest_translations");

                    b.HasIndex("ContestId", "LanguageCode")
                        .IsUnique()
                        .HasDatabaseName("ix_contest_translations_contest_id_language_code");

                    b.ToTable("contest_translations", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Problem", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("ContestId")
                        .HasColumnType("integer")
                        .HasColumnName("contest_id");

                    b.Property<Guid>("GuidContestId")
                        .HasColumnType("uuid")
                        .HasColumnName("guid_contest_id");

                    b.Property<string>("Index")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("index");

                    b.Property<double>("Points")
                        .HasColumnType("double precision")
                        .HasColumnName("points");

                    b.Property<int>("Rating")
                        .HasColumnType("integer")
                        .HasColumnName("rating");

                    b.Property<int>("SolvedCount")
                        .HasColumnType("integer")
                        .HasColumnName("solved_count");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("type");

                    b.HasKey("Id")
                        .HasName("pk_problems");

                    b.HasIndex("GuidContestId")
                        .HasDatabaseName("ix_problems_guid_contest_id");

                    b.HasIndex("ContestId", "Index")
                        .IsUnique()
                        .HasDatabaseName("ix_problems_contest_id_index");

                    b.ToTable("problems", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.ProblemResult", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<long?>("BestSubmissionTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("best_submission_time_seconds");

                    b.Property<string>("Index")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("index");

                    b.Property<int?>("Penalty")
                        .HasColumnType("integer")
                        .HasColumnName("penalty");

                    b.Property<double>("Points")
                        .HasColumnType("double precision")
                        .HasColumnName("points");

                    b.Property<Guid>("RanklistRowId")
                        .HasColumnType("uuid")
                        .HasColumnName("ranklist_row_id");

                    b.Property<int>("RejectedAttemptCount")
                        .HasColumnType("integer")
                        .HasColumnName("rejected_attempt_count");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("type");

                    b.HasKey("Id")
                        .HasName("pk_problem_results");

                    b.HasIndex("RanklistRowId", "Index")
                        .IsUnique()
                        .HasDatabaseName("ix_problem_results_ranklist_row_id_index");

                    b.ToTable("problem_results", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.ProblemTranslation", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("LanguageCode")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("language_code");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("name");

                    b.Property<Guid>("ProblemId")
                        .HasColumnType("uuid")
                        .HasColumnName("problem_id");

                    b.HasKey("Id")
                        .HasName("pk_problem_translations");

                    b.HasIndex("ProblemId", "LanguageCode")
                        .IsUnique()
                        .HasDatabaseName("ix_problem_translations_problem_id_language_code");

                    b.ToTable("problem_translations", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.RanklistRow", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("ContestId")
                        .HasColumnType("integer")
                        .HasColumnName("contest_id");

                    b.Property<string>("Handle")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("handle");

                    b.Property<long?>("LastSubmissionTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("last_submission_time_seconds");

                    b.Property<List<string>>("MemberHandles")
                        .IsRequired()
                        .HasColumnType("text[]")
                        .HasColumnName("member_handles");

                    b.Property<string>("ParticipantType")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("participant_type");

                    b.Property<int?>("PartyId")
                        .HasColumnType("integer")
                        .HasColumnName("party_id");

                    b.Property<int>("Penalty")
                        .HasColumnType("integer")
                        .HasColumnName("penalty");

                    b.Property<double>("Points")
                        .HasColumnType("double precision")
                        .HasColumnName("points");

                    b.Property<int>("Rank")
                        .HasColumnType("integer")
                        .HasColumnName("rank");

                    b.Property<int>("SuccessfulHackCount")
                        .HasColumnType("integer")
                        .HasColumnName("successful_hack_count");

                    b.Property<string>("TeamName")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("team_name");

                    b.Property<int>("UnsuccessfulHackCount")
                        .HasColumnType("integer")
                        .HasColumnName("unsuccessful_hack_count");

                    b.HasKey("Id")
                        .HasName("pk_ranklist_rows");

                    b.HasIndex("ContestId", "PartyId", "ParticipantType")
                        .IsUnique()
                        .HasDatabaseName("ix_ranklist_rows_contest_id_party_id_participant_type")
                        .HasFilter("party_id IS NOT NULL");

                    b.ToTable("ranklist_rows", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Submission", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("ContestId")
                        .HasColumnType("integer")
                        .HasColumnName("contest_id");

                    b.Property<long>("CreationTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("creation_time_seconds");

                    b.Property<string>("Index")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("index");

                    b.Property<long>("MemoryConsumedBytes")
                        .HasColumnType("bigint")
                        .HasColumnName("memory_consumed_bytes");

                    b.Property<string>("ParticipantType")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("participant_type");

                    b.Property<int>("PassedTestCount")
                        .HasColumnType("integer")
                        .HasColumnName("passed_test_count");

                    b.Property<string>("ProgrammingLanguage")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("programming_language");

                    b.Property<long>("RelativeTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("relative_time_seconds");

                    b.Property<decimal>("SubmissionId")
                        .HasColumnType("numeric(20,0)")
                        .HasColumnName("submission_id");

                    b.Property<string>("Testset")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("testset");

                    b.Property<int>("TimeConsumedMillis")
                        .HasColumnType("integer")
                        .HasColumnName("time_consumed_millis");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<string>("Verdict")
                        .HasColumnType("text")
                        .HasColumnName("verdict");

                    b.HasKey("Id")
                        .HasName("pk_submissions");

                    b.HasIndex("SubmissionId")
                        .IsUnique()
                        .HasDatabaseName("ix_submissions_submission_id");

                    b.HasIndex("UserId", "ContestId", "Index", "Verdict")
                        .HasDatabaseName("ix_submissions_user_id_contest_id_index_verdict");

                    b.ToTable("submissions", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Tag", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("name");

                    b.Property<int>("Priority")
                        .HasColumnType("integer")
                        .HasColumnName("priority");

                    b.HasKey("Id")
                        .HasName("pk_tags");

                    b.ToTable("tags", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.User", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("Avatar")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("avatar");

                    b.Property<string>("City")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("city");

                    b.Property<int>("Contribution")
                        .HasColumnType("integer")
                        .HasColumnName("contribution");

                    b.Property<string>("Country")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("country");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("email");

                    b.Property<string>("FirstName")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("first_name");

                    b.Property<int>("FriendOfCount")
                        .HasColumnType("integer")
                        .HasColumnName("friend_of_count");

                    b.Property<int>("Grade")
                        .HasColumnType("integer")
                        .HasColumnName("grade");

                    b.Property<string>("Handle")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("handle");

                    b.Property<string>("LastName")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("last_name");

                    b.Property<long>("LastOnlineTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("last_online_time_seconds");

                    b.Property<string>("MaxRank")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("max_rank");

                    b.Property<int>("MaxRating")
                        .HasColumnType("integer")
                        .HasColumnName("max_rating");

                    b.Property<string>("OpenId")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("open_id");

                    b.Property<string>("Organization")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("organization");

                    b.Property<string>("Rank")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("rank");

                    b.Property<int>("Rating")
                        .HasColumnType("integer")
                        .HasColumnName("rating");

                    b.Property<long>("RegistrationTimeSeconds")
                        .HasColumnType("bigint")
                        .HasColumnName("registration_time_seconds");

                    b.Property<string>("TitlePhoto")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("title_photo");

                    b.Property<string>("VkId")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("vk_id");

                    b.HasKey("Id")
                        .HasName("pk_users");

                    b.HasIndex("Handle")
                        .IsUnique()
                        .HasDatabaseName("ix_users_handle");

                    b.ToTable("users", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserCredential", b =>
                {
                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<bool>("AdminActivated")
                        .HasColumnType("boolean")
                        .HasColumnName("admin_activated");

                    b.Property<int>("FailedAttempts")
                        .HasColumnType("integer")
                        .HasColumnName("failed_attempts");

                    b.Property<DateTimeOffset?>("LockedUntil")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("locked_until");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("password_hash");

                    b.Property<string>("SecurityStamp")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("security_stamp");

                    b.HasKey("UserId")
                        .HasName("pk_user_credentials");

                    b.ToTable("user_credentials", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserProblemPreferences", b =>
                {
                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<string>("FiltersJson")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("filters_json");

                    b.HasKey("UserId")
                        .HasName("pk_user_problem_preferences");

                    b.ToTable("user_problem_preferences", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserProblemProgress", b =>
                {
                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<int>("ContestId")
                        .HasColumnType("integer")
                        .HasColumnName("contest_id");

                    b.Property<string>("Index")
                        .HasColumnType("text")
                        .HasColumnName("index");

                    b.Property<bool>("HasFailedAttempt")
                        .HasColumnType("boolean")
                        .HasColumnName("has_failed_attempt");

                    b.Property<bool>("IsDeferred")
                        .HasColumnType("boolean")
                        .HasColumnName("is_deferred");

                    b.Property<bool>("IsSolved")
                        .HasColumnType("boolean")
                        .HasColumnName("is_solved");

                    b.HasKey("UserId", "ContestId", "Index")
                        .HasName("pk_user_problem_progress");

                    b.ToTable("user_problem_progress", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserProblemSync", b =>
                {
                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<DateTimeOffset?>("LastAttemptAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("last_attempt_at");

                    b.Property<DateTimeOffset?>("LastSuccessAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("last_success_at");

                    b.HasKey("UserId")
                        .HasName("pk_user_problem_sync");

                    b.ToTable("user_problem_sync", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("AccessFailedCount")
                        .HasColumnType("integer")
                        .HasColumnName("access_failed_count");

                    b.Property<bool>("AdminActivated")
                        .HasColumnType("boolean")
                        .HasColumnName("admin_activated");

                    b.Property<string>("ConcurrencyStamp")
                        .IsConcurrencyToken()
                        .HasColumnType("text")
                        .HasColumnName("concurrency_stamp");

                    b.Property<string>("Email")
                        .HasMaxLength(256)
                        .HasColumnType("character varying(256)")
                        .HasColumnName("email");

                    b.Property<bool>("EmailConfirmed")
                        .HasColumnType("boolean")
                        .HasColumnName("email_confirmed");

                    b.Property<bool>("LockoutEnabled")
                        .HasColumnType("boolean")
                        .HasColumnName("lockout_enabled");

                    b.Property<DateTimeOffset?>("LockoutEnd")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("lockout_end");

                    b.Property<string>("NormalizedEmail")
                        .HasMaxLength(256)
                        .HasColumnType("character varying(256)")
                        .HasColumnName("normalized_email");

                    b.Property<string>("NormalizedUserName")
                        .HasMaxLength(256)
                        .HasColumnType("character varying(256)")
                        .HasColumnName("normalized_user_name");

                    b.Property<string>("PasswordHash")
                        .HasColumnType("text")
                        .HasColumnName("password_hash");

                    b.Property<string>("PhoneNumber")
                        .HasColumnType("text")
                        .HasColumnName("phone_number");

                    b.Property<bool>("PhoneNumberConfirmed")
                        .HasColumnType("boolean")
                        .HasColumnName("phone_number_confirmed");

                    b.Property<string>("SecurityStamp")
                        .HasColumnType("text")
                        .HasColumnName("security_stamp");

                    b.Property<bool>("TwoFactorEnabled")
                        .HasColumnType("boolean")
                        .HasColumnName("two_factor_enabled");

                    b.Property<string>("UserName")
                        .HasMaxLength(256)
                        .HasColumnType("character varying(256)")
                        .HasColumnName("user_name");

                    b.HasKey("Id")
                        .HasName("pk_identity_users");

                    b.HasIndex("NormalizedEmail")
                        .HasDatabaseName("EmailIndex");

                    b.HasIndex("NormalizedUserName")
                        .IsUnique()
                        .HasDatabaseName("UserNameIndex");

                    b.ToTable("identity_users", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.RefreshToken", b =>
                {
                    b.Property<string>("TokenHash")
                        .HasMaxLength(64)
                        .HasColumnType("character varying(64)")
                        .HasColumnName("token_hash");

                    b.Property<DateTimeOffset>("ExpiresAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("expires_at");

                    b.Property<DateTimeOffset?>("RevokedAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("revoked_at");

                    b.Property<string>("SecurityStamp")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("security_stamp");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<Guid>("Version")
                        .IsConcurrencyToken()
                        .HasColumnType("uuid")
                        .HasColumnName("version");

                    b.HasKey("TokenHash")
                        .HasName("pk_refresh_tokens");

                    b.HasIndex("ExpiresAt")
                        .HasDatabaseName("ix_refresh_tokens_expires_at");

                    b.HasIndex("UserId")
                        .HasDatabaseName("ix_refresh_tokens_user_id");

                    b.ToTable("refresh_tokens", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRole<System.Guid>", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("ConcurrencyStamp")
                        .IsConcurrencyToken()
                        .HasColumnType("text")
                        .HasColumnName("concurrency_stamp");

                    b.Property<string>("Name")
                        .HasMaxLength(256)
                        .HasColumnType("character varying(256)")
                        .HasColumnName("name");

                    b.Property<string>("NormalizedName")
                        .HasMaxLength(256)
                        .HasColumnType("character varying(256)")
                        .HasColumnName("normalized_name");

                    b.HasKey("Id")
                        .HasName("pk_identity_roles");

                    b.HasIndex("NormalizedName")
                        .IsUnique()
                        .HasDatabaseName("RoleNameIndex");

                    b.ToTable("identity_roles", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<System.Guid>", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<string>("ClaimType")
                        .HasColumnType("text")
                        .HasColumnName("claim_type");

                    b.Property<string>("ClaimValue")
                        .HasColumnType("text")
                        .HasColumnName("claim_value");

                    b.Property<Guid>("RoleId")
                        .HasColumnType("uuid")
                        .HasColumnName("role_id");

                    b.HasKey("Id")
                        .HasName("pk_identity_role_claims");

                    b.HasIndex("RoleId")
                        .HasDatabaseName("ix_identity_role_claims_role_id");

                    b.ToTable("identity_role_claims", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<System.Guid>", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<string>("ClaimType")
                        .HasColumnType("text")
                        .HasColumnName("claim_type");

                    b.Property<string>("ClaimValue")
                        .HasColumnType("text")
                        .HasColumnName("claim_value");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.HasKey("Id")
                        .HasName("pk_identity_user_claims");

                    b.HasIndex("UserId")
                        .HasDatabaseName("ix_identity_user_claims_user_id");

                    b.ToTable("identity_user_claims", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<System.Guid>", b =>
                {
                    b.Property<string>("LoginProvider")
                        .HasColumnType("text")
                        .HasColumnName("login_provider");

                    b.Property<string>("ProviderKey")
                        .HasColumnType("text")
                        .HasColumnName("provider_key");

                    b.Property<string>("ProviderDisplayName")
                        .HasColumnType("text")
                        .HasColumnName("provider_display_name");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.HasKey("LoginProvider", "ProviderKey")
                        .HasName("pk_identity_user_logins");

                    b.HasIndex("UserId")
                        .HasDatabaseName("ix_identity_user_logins_user_id");

                    b.ToTable("identity_user_logins", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<System.Guid>", b =>
                {
                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<Guid>("RoleId")
                        .HasColumnType("uuid")
                        .HasColumnName("role_id");

                    b.HasKey("UserId", "RoleId")
                        .HasName("pk_identity_user_roles");

                    b.HasIndex("RoleId")
                        .HasDatabaseName("ix_identity_user_roles_role_id");

                    b.ToTable("identity_user_roles", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<System.Guid>", b =>
                {
                    b.Property<Guid>("UserId")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.Property<string>("LoginProvider")
                        .HasColumnType("text")
                        .HasColumnName("login_provider");

                    b.Property<string>("Name")
                        .HasColumnType("text")
                        .HasColumnName("name");

                    b.Property<string>("Value")
                        .HasColumnType("text")
                        .HasColumnName("value");

                    b.HasKey("UserId", "LoginProvider", "Name")
                        .HasName("pk_identity_user_tokens");

                    b.ToTable("identity_user_tokens", (string)null);
                });

            modelBuilder.Entity("ProblemTag", b =>
                {
                    b.Property<Guid>("ProblemsId")
                        .HasColumnType("uuid")
                        .HasColumnName("problems_id");

                    b.Property<Guid>("TagsId")
                        .HasColumnType("uuid")
                        .HasColumnName("tags_id");

                    b.HasKey("ProblemsId", "TagsId")
                        .HasName("pk_problem_tag");

                    b.HasIndex("TagsId")
                        .HasDatabaseName("ix_problem_tag_tags_id");

                    b.ToTable("problem_tag", (string)null);
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.ContestTranslation", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.Contest", null)
                        .WithMany("ContestTranslations")
                        .HasForeignKey("ContestId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_contest_translations_contests_contest_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Problem", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.Contest", "Contest")
                        .WithMany()
                        .HasForeignKey("GuidContestId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_problems_contests_guid_contest_id");

                    b.Navigation("Contest");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.ProblemResult", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.RanklistRow", null)
                        .WithMany("ProblemResults")
                        .HasForeignKey("RanklistRowId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_problem_results_ranklist_rows_ranklist_row_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.ProblemTranslation", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.Problem", null)
                        .WithMany("ProblemTranslations")
                        .HasForeignKey("ProblemId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_problem_translations_problems_problem_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Submission", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.User", "User")
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_submissions_profiles_user_id");

                    b.Navigation("User");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserCredential", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.User", null)
                        .WithOne()
                        .HasForeignKey("Etrx.Core.Domain.Entities.UserCredential", "UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_user_credentials_profiles_user_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserProblemPreferences", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.User", null)
                        .WithOne()
                        .HasForeignKey("Etrx.Core.Domain.Entities.UserProblemPreferences", "UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_user_problem_preferences_profiles_user_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserProblemProgress", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.User", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_user_problem_progress_profiles_user_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.UserProblemSync", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.User", null)
                        .WithOne()
                        .HasForeignKey("Etrx.Core.Domain.Entities.UserProblemSync", "UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_user_problem_sync_profiles_user_id");
                });

            modelBuilder.Entity("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.User", null)
                        .WithOne()
                        .HasForeignKey("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", "Id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_users_users_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.RefreshToken", b =>
                {
                    b.HasOne("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_refresh_tokens_identity_users_user_id");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<System.Guid>", b =>
                {
                    b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole<System.Guid>", null)
                        .WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_role_claims_identity_roles_role_id");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<System.Guid>", b =>
                {
                    b.HasOne("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_user_claims_identity_users_user_id");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<System.Guid>", b =>
                {
                    b.HasOne("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_user_logins_identity_users_user_id");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<System.Guid>", b =>
                {
                    b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole<System.Guid>", null)
                        .WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_user_roles_identity_roles_role_id");

                    b.HasOne("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_user_roles_identity_users_user_id");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<System.Guid>", b =>
                {
                    b.HasOne("Etrx.Core.Infrastructure.Persistence.Identity.ApplicationUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_identity_user_tokens_identity_users_user_id");
                });

            modelBuilder.Entity("ProblemTag", b =>
                {
                    b.HasOne("Etrx.Core.Domain.Entities.Problem", null)
                        .WithMany()
                        .HasForeignKey("ProblemsId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_problem_tag_problems_problems_id");

                    b.HasOne("Etrx.Core.Domain.Entities.Tag", null)
                        .WithMany()
                        .HasForeignKey("TagsId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_problem_tag_tags_tags_id");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Contest", b =>
                {
                    b.Navigation("ContestTranslations");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.Problem", b =>
                {
                    b.Navigation("ProblemTranslations");
                });

            modelBuilder.Entity("Etrx.Core.Domain.Entities.RanklistRow", b =>
                {
                    b.Navigation("ProblemResults");
                });
#pragma warning restore 612, 618
        }
    }
}
