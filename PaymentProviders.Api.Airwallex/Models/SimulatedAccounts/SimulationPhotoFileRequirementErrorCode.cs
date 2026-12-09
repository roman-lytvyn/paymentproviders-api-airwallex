namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Error code for what caused this requirement.</summary>
public static class SimulationPhotoFileRequirementErrorCode
{
    public const string FaceCloseToBorder = "FACE_CLOSE_TO_BORDER";

    public const string FaceCropped = "FACE_CROPPED";

    public const string FaceIsBlocked = "FACE_IS_BLOCKED";

    public const string FaceNotFound = "FACE_NOT_FOUND";

    public const string FaceOverRotated = "FACE_OVER_ROTATED";

    public const string FaceTooClose = "FACE_TOO_CLOSE";

    public const string FaceTooSmall = "FACE_TOO_SMALL";

    public const string FailedToProcessImage = "FAILED_TO_PROCESS_IMAGE";

    public const string LivenessCheckFailed = "LIVENESS_CHECK_FAILED";

    public const string Other = "OTHER";

    public const string TooManyFaces = "TOO_MANY_FACES";

    public const string Unknown = "UNKNOWN";
}
