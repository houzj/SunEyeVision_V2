// rea decompile_all
// name: FUN_180003070
// address: 0x180003070
// body: available
// range: 0x180003070-0x18000329f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180003070(undefined8 *param_1)

{
  undefined8 *puVar1;
  int iVar2;
  char cVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  HANDLE pvVar8;
  void *local_30 [3];
  ulonglong local_18;
  
  FUN_18002e690();
  *param_1 = CMQCommBaseClient::vftable;
  lVar5 = 0;
  param_1[0x1c] = 0;
  puVar1 = param_1 + 0x1d;
  param_1[0x20] = 0xf;
  param_1[0x1f] = 0;
  *(undefined1 *)puVar1 = 0;
  FUN_180006430(puVar1,&DAT_18004388d,0);
  *(undefined1 *)(param_1 + 0x21) = 0;
  param_1[0x25] = 0xf;
  param_1[0x24] = 0;
  *(undefined1 *)(param_1 + 0x22) = 0;
  FUN_180006430(param_1 + 0x22,&DAT_18004388d,0);
  param_1[0x26] = 0xffffffffffffffff;
  *(undefined4 *)(param_1 + 0x27) = 0xffffffff;
  *(undefined4 *)((longlong)param_1 + 0x13c) = 0;
  param_1[0x2b] = 0xf;
  param_1[0x2a] = 0;
  *(undefined1 *)(param_1 + 0x28) = 0;
  FUN_180006430(param_1 + 0x28,&DAT_18004388d,0);
  param_1[0x2f] = 0xf;
  param_1[0x2e] = 0;
  *(undefined1 *)(param_1 + 0x2c) = 0;
  FUN_180006430(param_1 + 0x2c,&DAT_18004388d,0);
  param_1[0x30] = 0;
  FUN_1800383d0(param_1 + 0x31);
  param_1[0x38] = 0;
  iVar2 = *(int *)(param_1 + 4);
  lVar4 = FUN_18003ef84(0x108,&DAT_18005ec89);
  if (lVar4 != 0) {
    lVar5 = FUN_18002b080(lVar4,iVar2 != 0);
  }
  param_1[0x1c] = lVar5;
  if ((lVar5 == 0) && (cVar3 = FUN_180002bf0(4), cVar3 != '\0')) {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,4,"[%s@%d] create CIocpTcpTransmitter failed",
                  "CMQCommBaseClient::CMQCommBaseClient",0x84);
  }
  puVar7 = (undefined8 *)FUN_180030e40(local_30);
  if (puVar1 != puVar7) {
    if (0xf < (ulonglong)param_1[0x20]) {
      operator_delete((void *)*puVar1);
    }
    param_1[0x20] = 0xf;
    param_1[0x1f] = 0;
    *(undefined1 *)puVar1 = 0;
    FUN_1800060f0(puVar1,puVar7);
  }
  if (0xf < local_18) {
    operator_delete(local_30[0]);
  }
  FUN_180004620(param_1);
  LOCK();
  *(undefined4 *)(param_1 + 0x36) = 0;
  UNLOCK();
  pvVar8 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
  if (pvVar8 != (HANDLE)0x0) {
    param_1[0x37] = pvVar8;
  }
  pvVar8 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCSTR)0x0);
  param_1[0x38] = pvVar8;
  return param_1;
}

