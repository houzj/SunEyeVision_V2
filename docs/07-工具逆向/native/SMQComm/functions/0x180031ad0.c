// rea decompile_all
// name: FUN_180031ad0
// address: 0x180031ad0
// body: available
// range: 0x180031ad0-0x180031ca2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180031ad0(undefined8 *param_1)

{
  longlong *plVar1;
  undefined8 uVar2;
  HANDLE pvVar3;
  longlong *plVar4;
  
  FUN_18002e690();
  *param_1 = CMQCommBaseServer::vftable;
  *(undefined4 *)(param_1 + 0x1c) = 0xffffffff;
  FUN_1800383d0(param_1 + 0x1d);
  param_1[0x22] = 0;
  param_1[0x23] = 0;
  uVar2 = FUN_180029670();
  param_1[0x22] = uVar2;
  param_1[0x27] = 0xf;
  param_1[0x26] = 0;
  *(undefined1 *)(param_1 + 0x24) = 0;
  FUN_180006430(param_1 + 0x24,&DAT_18004388d,0);
  FUN_180028490(param_1 + 0x28);
  param_1[0x2e] = 0;
  param_1[0x2f] = 0;
  uVar2 = FUN_1800341c0();
  param_1[0x2e] = uVar2;
  *(undefined4 *)(param_1 + 0x31) = 0;
  param_1[0x33] = 0;
  param_1[0x34] = 0;
  uVar2 = FUN_180034170();
  param_1[0x33] = uVar2;
  FUN_1800383d0(param_1 + 0x35);
  param_1[0x3d] = 0;
  param_1[0x3e] = 0;
  *(undefined1 *)(param_1 + 0x3f) = 1;
  FUN_180032f70(param_1);
  plVar1 = (longlong *)param_1[0x22];
  plVar4 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x22] + 8) = param_1[0x22];
  param_1[0x23] = 0;
  if (plVar4 != (longlong *)param_1[0x22]) {
    do {
      plVar1 = (longlong *)*plVar4;
      operator_delete(plVar4);
      plVar4 = plVar1;
    } while (plVar1 != (longlong *)param_1[0x22]);
  }
  pvVar3 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
  if (pvVar3 != (HANDLE)0x0) {
    param_1[0x30] = pvVar3;
  }
  param_1[0x32] = 0xffffffffffffffff;
  pvVar3 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
  if (pvVar3 != (HANDLE)0x0) {
    param_1[0x3a] = pvVar3;
  }
  param_1[0x3b] = 0;
  *(undefined4 *)(param_1 + 0x3c) = 0;
  LOCK();
  *(undefined4 *)((longlong)param_1 + 0x1e4) = 0;
  UNLOCK();
  pvVar3 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
  if (pvVar3 != (HANDLE)0x0) {
    param_1[0x3e] = pvVar3;
  }
  return param_1;
}

