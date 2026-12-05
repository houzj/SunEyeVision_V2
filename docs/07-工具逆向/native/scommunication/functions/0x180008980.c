// rea decompile_all
// name: CHKR_CommunicationHkrmq::HKR_Write
// address: 0x180008980
// body: available
// range: 0x180008980-0x1800089e3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800089c4 to 0x180008580 FUN_180008580 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual int __cdecl CHKR_CommunicationHkrmq::HKR_Write(struct HKR_COMM_WRITE_INFO__ const
   * __ptr64 const) __ptr64 */

int __thiscall
CHKR_CommunicationHkrmq::HKR_Write(CHKR_CommunicationHkrmq *this,HKR_COMM_WRITE_INFO__ *param_1)

{
  int iVar1;
  
                    /* 0x8980  286
                       ?HKR_Write@CHKR_CommunicationHkrmq@@UEAAHQEBUHKR_COMM_WRITE_INFO__@@@Z */
  if (((param_1 != (HKR_COMM_WRITE_INFO__ *)0x0) && (*(longlong *)param_1 != 0)) &&
     (*(longlong *)(param_1 + 8) != 0)) {
    if ((*(longlong *)(this + 0x18) != 0) && (DAT_18001d7e0 != (code *)0x0)) {
      iVar1 = (*DAT_18001d7e0)(*(longlong *)(this + 0x18),*(longlong *)param_1,
                               *(undefined4 *)(param_1 + 8),0);
      if (iVar1 != 0) {
        iVar1 = FUN_180008580(iVar1);
        return iVar1;
      }
      return 0;
    }
    return -0x1ffffff1;
  }
  return -0x1fffffff;
}

