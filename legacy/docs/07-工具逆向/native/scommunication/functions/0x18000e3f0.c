// rea decompile_all
// name: FUN_18000e3f0
// address: 0x18000e3f0
// body: available
// range: 0x18000e3f0-0x18000e4ca inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000e3f0(undefined8 param_1,CHKR_CommunicationBase *param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  void *pvVar4;
  CHKR_CommunicationBase *pCVar5;
  CHKR_CommunicationBase local_res8 [8];
  CHKR_CommunicationBase local_res10 [8];
  
  cVar1 = *(char *)((longlong)*(longlong **)((longlong)DAT_18001d8c8 + 8) + 0x19);
  plVar3 = *(longlong **)((longlong)DAT_18001d8c8 + 8);
  while (cVar1 == '\0') {
    param_2 = (CHKR_CommunicationBase *)plVar3[2];
    FUN_180003ef0(&DAT_18001d8c8,(longlong *)param_2);
    plVar2 = (longlong *)*plVar3;
    pCVar5 = local_res8;
    CHKR_CommunicationBase::operator=(pCVar5,param_2);
    CHKR_CommunicationBase::HKR_DestroyRes(pCVar5);
    CHKR_CommunicationBase::operator=(local_res10,param_2);
    operator_delete(plVar3);
    plVar3 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  *(void **)((longlong)DAT_18001d8c8 + 8) = DAT_18001d8c8;
  pCVar5 = local_res8;
  *(void **)DAT_18001d8c8 = DAT_18001d8c8;
  *(void **)((longlong)DAT_18001d8c8 + 0x10) = DAT_18001d8c8;
  pvVar4 = DAT_18001d8c8;
  _DAT_18001d8d0 = 0;
  CHKR_CommunicationBase::operator=(pCVar5,param_2);
  CHKR_CommunicationBase::HKR_DestroyRes(pCVar5);
  pCVar5 = local_res8;
  CHKR_CommunicationBase::operator=(pCVar5,param_2);
  CHKR_CommunicationBase::HKR_DestroyRes(pCVar5);
  pCVar5 = local_res8;
  CHKR_CommunicationBase::operator=(pCVar5,param_2);
  CHKR_CommunicationBase::HKR_DestroyRes(pCVar5);
  CHKR_CommunicationBase::operator=(local_res8,param_2);
  operator_delete(pvVar4);
  return;
}

