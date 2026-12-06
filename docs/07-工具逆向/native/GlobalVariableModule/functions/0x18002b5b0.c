// rea decompile_all
// name: FUN_18002b5b0
// address: 0x18002b5b0
// body: available
// range: 0x18002b5b0-0x18002b9d3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002b5b0(longlong param_1,undefined8 *param_2,char *param_3)

{
  byte bVar1;
  undefined1 uVar2;
  uint uVar3;
  longlong lVar4;
  byte *pbVar5;
  void *_Src;
  ulonglong uVar6;
  uint *puVar7;
  undefined4 *puVar8;
  undefined1 *puVar9;
  double dVar10;
  undefined1 auStackY_118 [32];
  int local_e4;
  longlong local_e0;
  int local_d4;
  int local_d0;
  float local_cc;
  int local_c8;
  longlong local_c0;
  rsize_t local_b8;
  ulonglong local_b0;
  undefined1 *local_a8;
  undefined8 local_a0;
  undefined1 *local_98;
  uint local_90;
  uint local_8c;
  undefined1 local_88 [64];
  undefined4 local_48;
  undefined1 local_44 [12];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_a0 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_118;
  local_e4 = 0;
  if (param_3 == (char *)0x0) {
    local_c8 = -0x1fffffff;
    FUN_180016480((longlong)param_2);
  }
  else {
    uVar2 = VM_M_SetGlobalVarLockStatus
                      (*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),1);
    lVar4 = FUN_180009510(param_2);
    pbVar5 = (byte *)(lVar4 + 0x129);
    lVar4 = (longlong)&DAT_180057b14 - (longlong)pbVar5;
    do {
      bVar1 = *pbVar5;
      if (bVar1 != pbVar5[lVar4]) {
        uVar3 = -(uint)(bVar1 < pbVar5[lVar4]) | 1;
        goto LAB_18002b66b;
      }
      pbVar5 = pbVar5 + 1;
    } while (bVar1 != 0);
    uVar3 = 0;
LAB_18002b66b:
    if (uVar3 == 0) {
      local_d4 = atoi(param_3);
      lVar4 = FUN_180009510(param_2);
      local_e4 = FUN_1800295b0(param_1,(char *)(lVar4 + 0x29),(longlong)&local_d4,1,uVar2,'\0');
    }
    else {
      lVar4 = FUN_180009510(param_2);
      pbVar5 = (byte *)(lVar4 + 0x129);
      lVar4 = (longlong)"float" - (longlong)pbVar5;
      do {
        bVar1 = *pbVar5;
        if (bVar1 != pbVar5[lVar4]) {
          uVar3 = -(uint)(bVar1 < pbVar5[lVar4]) | 1;
          goto LAB_18002b6f9;
        }
        pbVar5 = pbVar5 + 1;
      } while (bVar1 != 0);
      uVar3 = 0;
LAB_18002b6f9:
      if (uVar3 == 0) {
        dVar10 = atof(param_3);
        local_cc = (float)dVar10;
        lVar4 = FUN_180009510(param_2);
        local_e4 = FUN_180029eb0(param_1,(char *)(lVar4 + 0x29),&local_cc,1,uVar2,'\0');
      }
      else {
        lVar4 = FUN_180009510(param_2);
        pbVar5 = (byte *)(lVar4 + 0x129);
        lVar4 = (longlong)"string" - (longlong)pbVar5;
        do {
          bVar1 = *pbVar5;
          if (bVar1 != pbVar5[lVar4]) {
            uVar3 = -(uint)(bVar1 < pbVar5[lVar4]) | 1;
            goto LAB_18002b78d;
          }
          pbVar5 = pbVar5 + 1;
        } while (bVar1 != 0);
        uVar3 = 0;
LAB_18002b78d:
        if (uVar3 == 0) {
          local_98 = (undefined1 *)0x0;
          puVar7 = &local_90;
          for (lVar4 = 8; lVar4 != 0; lVar4 = lVar4 + -1) {
            *(undefined1 *)puVar7 = 0;
            puVar7 = (uint *)((longlong)puVar7 + 1);
          }
          puVar9 = local_88;
          for (lVar4 = 0x40; lVar4 != 0; lVar4 = lVar4 + -1) {
            *puVar9 = 0;
            puVar9 = puVar9 + 1;
          }
          puVar8 = &local_48;
          for (lVar4 = 4; lVar4 != 0; lVar4 = lVar4 + -1) {
            *(undefined1 *)puVar8 = 0;
            puVar8 = (undefined4 *)((longlong)puVar8 + 1);
          }
          puVar9 = local_44;
          for (lVar4 = 0xc; lVar4 != 0; lVar4 = lVar4 + -1) {
            *puVar9 = 0;
            puVar9 = puVar9 + 1;
          }
          basic_string<>(local_38,param_3);
          local_c0 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
          local_e0 = -1;
          do {
            local_e0 = local_e0 + 1;
          } while (*(char *)(local_c0 + local_e0) != '\0');
          local_90 = (int)local_e0 + 1;
          local_a8 = (undefined1 *)thunk_FUN_1800502e4((ulonglong)local_90);
          local_48 = 1;
          local_98 = local_a8;
          if (local_a8 == (undefined1 *)0x0) {
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_38);
            FUN_18001b830((longlong *)&local_98);
            FUN_180016480((longlong)param_2);
            return -0x1ffffffe;
          }
          local_b0 = (ulonglong)local_90;
          puVar9 = local_a8;
          for (uVar6 = local_b0; uVar6 != 0; uVar6 = uVar6 - 1) {
            *puVar9 = 0;
            puVar9 = puVar9 + 1;
          }
          local_b8 = (rsize_t)local_90;
          _Src = (void *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
          memcpy_s(local_98,(ulonglong)local_90,_Src,local_b8);
          local_8c = local_90;
          lVar4 = FUN_180009510(param_2);
          local_e4 = FUN_18002a7b0(param_1,(char *)(lVar4 + 0x29),(longlong)&local_98,1,uVar2,'\0');
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_38);
          FUN_18001b830((longlong *)&local_98);
        }
      }
    }
    VM_M_SetGlobalVarLockStatus(*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),0);
    local_d0 = local_e4;
    FUN_180016480((longlong)param_2);
    local_c8 = local_d0;
  }
  return local_c8;
}

