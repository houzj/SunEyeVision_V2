// rea decompile_all
// name: CHKR_CommunicationNanomsg::HKR_Read
// address: 0x180004a00
// body: available
// range: 0x180004a00-0x180004aee inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual int __cdecl CHKR_CommunicationNanomsg::HKR_Read(struct HKR_COMM_READ_INFO__ *
   __ptr64 const) __ptr64 */

int __thiscall
CHKR_CommunicationNanomsg::HKR_Read(CHKR_CommunicationNanomsg *this,HKR_COMM_READ_INFO__ *param_1)

{
  HKR_COMM_READ_INFO__ *pHVar1;
  int iVar2;
  code *pcVar3;
  HKR_COMM_READ_INFO__ *pHVar4;
  undefined8 uVar5;
  
                    /* 0x4a00  272
                       ?HKR_Read@CHKR_CommunicationNanomsg@@UEAAHQEAUHKR_COMM_READ_INFO__@@@Z */
  if ((param_1 == (HKR_COMM_READ_INFO__ *)0x0) ||
     ((*(int *)param_1 != 1 &&
      ((*(longlong *)(param_1 + 0x10) == 0 || (*(longlong *)(param_1 + 8) == 0)))))) {
    return -0x1fffffff;
  }
  if ((*(int *)(this + 8) == 0) || (DAT_18001d6b0 == (code *)0x0)) {
    return -0x1ffffff1;
  }
  pcVar3 = DAT_18001d6b0;
  if (*(longlong *)(this + 0x10) != 0) {
    (*DAT_18001d6a8)();
    pcVar3 = DAT_18001d6b0;
    *(undefined8 *)(this + 0x10) = 0;
  }
  pHVar1 = param_1 + 8;
  if (*(int *)param_1 == 1) {
    uVar5 = 0xffffffffffffffff;
    pHVar4 = pHVar1;
  }
  else {
    pHVar4 = *(HKR_COMM_READ_INFO__ **)pHVar1;
    uVar5 = *(undefined8 *)(param_1 + 0x10);
  }
  iVar2 = (*pcVar3)(*(undefined4 *)(this + 8),pHVar4,uVar5,0);
  if (iVar2 < 0) {
    return -0x1ffffef8;
  }
  *(longlong *)(param_1 + 0x18) = (longlong)iVar2;
  if (*(int *)param_1 == 1) {
    *(longlong *)(this + 0x10) = *(longlong *)pHVar1;
  }
  return 0;
}

