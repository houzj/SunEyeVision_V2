// rea decompile_all
// name: FUN_180022d40
// address: 0x180022d40
// body: available
// range: 0x180022d40-0x180022f7a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180022d40(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  short sVar1;
  int iVar2;
  short *psVar3;
  undefined *puVar4;
  char cVar5;
  longlong lVar6;
  undefined4 uVar7;
  uint uVar8;
  undefined1 auStack_2e8 [32];
  undefined1 local_2c8;
  char local_2c7;
  longlong local_2c0;
  undefined4 local_2b8;
  undefined4 uStack_2b4;
  undefined ***pppuStack_2b0;
  undefined4 local_2a8;
  char local_2a4;
  undefined8 local_2a0;
  undefined8 local_298;
  undefined *local_290;
  undefined4 local_288;
  undefined4 uStack_284;
  undefined4 uStack_280;
  undefined4 uStack_27c;
  undefined1 uStack_278;
  undefined1 uStack_277;
  undefined2 uStack_276;
  undefined **local_268;
  undefined1 *local_260;
  longlong local_258;
  undefined8 local_250;
  undefined1 local_248 [512];
  ulonglong local_48;
  
  uVar8 = (uint)((ulonglong)param_2 >> 0x20);
  uVar7 = (undefined4)param_2;
  local_2a0 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_2e8;
  local_2c8 = *(undefined1 *)((longlong)param_3 + 0x11);
  local_2c7 = '\0';
  FUN_18000a2e0();
  cVar5 = '\0';
  iVar2 = _ldsign(uVar7);
  if (iVar2 == 0) {
    if (((*(byte *)(param_3 + 2) & 1) != 0) && (cVar5 = ' ', (*(byte *)(param_3 + 2) & 2) != 0)) {
      cVar5 = '+';
    }
  }
  else {
    cVar5 = '-';
    uVar8 = uVar8 ^ 0x80000000;
  }
  local_2b8 = *(undefined4 *)param_3;
  uStack_2b4 = *(undefined4 *)((longlong)param_3 + 4);
  pppuStack_2b0 = (undefined ***)param_3[1];
  local_2a8 = *(undefined4 *)(param_3 + 2);
  local_298 = CONCAT44(uVar8,uVar7);
  local_2c0 = param_1;
  local_2a4 = cVar5;
  sVar1 = _ldtest(&local_298);
  if (sVar1 == 2) {
    puVar4 = &DAT_180044f24;
    local_290 = &DAT_180044f28;
  }
  else {
    local_298 = CONCAT44(uVar8,uVar7);
    sVar1 = _ldtest(&local_298);
    if (sVar1 != 1) {
      memset(&local_268,0,0x218);
      local_258 = 0;
      local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
      local_260 = local_248;
      local_250 = 500;
      local_288 = *(undefined4 *)param_3;
      uStack_284 = *(undefined4 *)((longlong)param_3 + 4);
      uStack_280 = *(undefined4 *)(param_3 + 1);
      uStack_27c = *(undefined4 *)((longlong)param_3 + 0xc);
      uStack_278 = (undefined1)*(undefined4 *)(param_3 + 2);
      uStack_276 = (undefined2)((uint)*(undefined4 *)(param_3 + 2) >> 0x10);
      uStack_277 = local_2c8;
      FUN_18000a650(uVar7,&local_268,
                    CONCAT26(uStack_276,CONCAT15(local_2c8,*(undefined5 *)((longlong)param_3 + 0xc))
                            ));
      lVar6 = local_258;
      local_298 = *param_3;
      iVar2 = *(int *)(param_3 + 1);
      if (iVar2 == 4) {
        if (cVar5 != '\0') {
          psVar3 = (short *)FUN_180022010(param_1,1);
          *psVar3 = (short)cVar5;
          cVar5 = '\0';
          if ((int)local_298 != 0) {
            local_298 = CONCAT44(local_298._4_4_,(int)local_298 + -1);
          }
        }
        local_290 = (undefined *)CONCAT44(local_290._4_4_,2);
      }
      else {
        if (iVar2 == 0) {
          iVar2 = 2;
        }
        local_290 = (undefined *)CONCAT44(local_290._4_4_,iVar2);
        if (cVar5 != '\0') {
          lVar6 = local_258 + 1;
        }
      }
      local_2b8 = CONCAT31(local_2b8._1_3_,cVar5);
      pppuStack_2b0 = &local_268;
      local_2c0 = lVar6;
      FUN_180023d90(param_1,&local_298,&local_2c0);
      local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
      if (local_260 == local_248) {
        return;
      }
      operator_delete(local_260);
      return;
    }
    puVar4 = &DAT_180044f2c;
    local_290 = &DAT_180044f30;
  }
  local_298 = CONCAT71(local_298._1_7_,cVar5);
  if (local_2c7 != '\0') {
    local_290 = puVar4;
  }
  FUN_1800240b0(param_1,&local_2b8,&local_298);
  return;
}

