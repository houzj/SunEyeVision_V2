// rea decompile_all
// name: CHKR_CommunicationNanomsg::HKR_GetLastErrorMsg
// address: 0x180005050
// body: available
// range: 0x180005050-0x18000509a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual char const * __ptr64 __cdecl CHKR_CommunicationNanomsg::HKR_GetLastErrorMsg(int)
   __ptr64 */

char * __thiscall
CHKR_CommunicationNanomsg::HKR_GetLastErrorMsg(CHKR_CommunicationNanomsg *this,int param_1)

{
  undefined4 uVar1;
  char *pcVar2;
  int *piVar3;
  
                    /* 0x5050  247  ?HKR_GetLastErrorMsg@CHKR_CommunicationNanomsg@@UEAAPEBDH@Z */
  if ((DAT_18001d678 != (code *)0x0) && (DAT_18001d670 != (code *)0x0)) {
    if (param_1 == 1) {
      piVar3 = _errno();
                    /* WARNING: Could not recover jumptable at 0x00018000508d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      pcVar2 = (char *)strerror(*piVar3);
      return pcVar2;
    }
    if (param_1 == 2) {
      uVar1 = (*DAT_18001d678)();
                    /* WARNING: Could not recover jumptable at 0x00018000507a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      pcVar2 = (char *)(*DAT_18001d670)(uVar1);
      return pcVar2;
    }
  }
  return (char *)0x0;
}

