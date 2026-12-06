// rea decompile_all
// name: CHKR_CommunicationPCIEMq::CHKR_CommunicationPCIEMq
// address: 0x180006a30
// body: available
// range: 0x180006a30-0x180006c98 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: __cdecl CHKR_CommunicationPCIEMq::CHKR_CommunicationPCIEMq(void) __ptr64 */

CHKR_CommunicationPCIEMq * __thiscall
CHKR_CommunicationPCIEMq::CHKR_CommunicationPCIEMq(CHKR_CommunicationPCIEMq *this)

{
  undefined8 uVar1;
  longlong *plVar2;
  undefined8 in_R8;
  undefined8 local_res10;
  undefined8 local_30 [3];
  
                    /* 0x6a30  36  ??0CHKR_CommunicationPCIEMq@@QEAA@XZ */
  *(undefined ***)this = vftable;
  *(undefined8 *)(this + 8) = 0;
  *(undefined8 *)(this + 0x10) = 0;
  uVar1 = FUN_180004090();
  *(undefined8 *)(this + 8) = uVar1;
  *(undefined8 *)(this + 0x18) = 0;
  local_res10 = 0x10000001e;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x1f;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x400000020;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x500000021;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x200000022;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x300000023;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 5;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x100000006;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x200000007;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x300000008;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  local_res10 = 0x400000009;
  plVar2 = (longlong *)FUN_1800079d0((undefined8 *)(this + 8),(undefined4 *)&local_res10);
  FUN_1800062e0((longlong *)(this + 8),local_30,in_R8,(int *)((longlong)plVar2 + 0x1c),plVar2);
  *(undefined8 *)(this + 0x18) = 0;
  return this;
}

