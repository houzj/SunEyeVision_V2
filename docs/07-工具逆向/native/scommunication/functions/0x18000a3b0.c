// rea decompile_all
// name: CHKR_CommunicationZeromq::HKR_GetOption
// address: 0x18000a3b0
// body: available
// range: 0x18000a3b0-0x18000a47f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: virtual int __cdecl CHKR_CommunicationZeromq::HKR_GetOption(struct HKR_COMM_OPTION_INFO__
   * __ptr64 const) __ptr64 */

int __thiscall
CHKR_CommunicationZeromq::HKR_GetOption
          (CHKR_CommunicationZeromq *this,HKR_COMM_OPTION_INFO__ *param_1)

{
  longlong lVar1;
  int iVar2;
  longlong *plVar3;
  undefined1 auStack_38 [32];
  longlong local_18;
  ulonglong local_10;
  
                    /* 0xa3b0  255
                       ?HKR_GetOption@CHKR_CommunicationZeromq@@UEAAHQEAUHKR_COMM_OPTION_INFO__@@@Z
                        */
  local_10 = DAT_18001c000 ^ (ulonglong)auStack_38;
  if (((param_1 == (HKR_COMM_OPTION_INFO__ *)0x0) ||
      (lVar1 = *(longlong *)(param_1 + 8), lVar1 == 0)) ||
     (local_18 = *(longlong *)(param_1 + 0x10), local_18 == 0)) {
    iVar2 = -0x1fffffff;
  }
  else if ((*(longlong *)(this + 8) == 0) || (DAT_18001d808 == (code *)0x0)) {
    iVar2 = -0x1ffffff1;
  }
  else {
    iVar2 = *(int *)param_1;
    if (((iVar2 == 1) || (iVar2 == 2)) || ((iVar2 == 3 || ((iVar2 == 4 || (iVar2 == 0x10)))))) {
      iVar2 = -0x1ffffff9;
    }
    else {
      plVar3 = FUN_1800056f0(&DAT_18001d8f0,(int *)param_1);
      iVar2 = (*DAT_18001d808)(*(undefined8 *)(this + 8),(int)*plVar3,lVar1,&local_18);
      if (-1 < iVar2) {
        *(longlong *)(param_1 + 0x18) = local_18;
        iVar2 = 0;
      }
    }
  }
  return iVar2;
}

