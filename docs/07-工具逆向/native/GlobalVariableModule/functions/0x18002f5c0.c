// rea decompile_all
// name: FUN_18002f5c0
// address: 0x18002f5c0
// body: available
// range: 0x18002f5c0-0x1800303e3 inclusive
// range: 0x1800303e6-0x180030461 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002f5c0(longlong param_1,longlong param_2,int param_3,int param_4,char param_5)

{
  int iVar1;
  int iVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined4 *puVar7;
  undefined8 uVar8;
  _String_val<std::_Simple_types<char>_> *p_Var9;
  longlong *plVar10;
  undefined1 auStackY_228 [32];
  int local_1f8;
  ulonglong local_1f0;
  uint local_1e0;
  uint local_1dc;
  undefined4 local_1c4;
  ulonglong local_1c0;
  int local_1b8;
  int local_1b4;
  int local_1b0 [4];
  int local_1a0;
  ulonglong local_198;
  longlong *local_190;
  ulonglong local_188;
  int local_180 [2];
  longlong *local_178;
  undefined8 *local_170;
  int local_168;
  int local_164;
  int local_160;
  int local_15c;
  _Container_base0 local_158 [24];
  undefined8 local_140;
  void *local_138;
  _Container_base0 local_130 [24];
  _Container_base0 local_118 [24];
  void *local_100;
  undefined8 local_f8;
  longlong local_e8;
  undefined4 local_e0;
  CHAR local_db [195];
  ulonglong local_18;
  
  local_f8 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_228;
  local_1f8 = 0;
  if (param_2 == 0) {
    local_1f8 = -0x1fffffff;
  }
  else if (param_3 < 1) {
    local_1f8 = -0x1fffffff;
  }
  else {
    for (local_1f0 = 0; local_1f0 < (ulonglong)(longlong)param_3; local_1f0 = local_1f0 + 1) {
      if (*(int *)(param_2 + 0x100 + local_1f0 * 0x130) == 0) {
        vector<>((undefined8 *)local_118);
        local_1f8 = FUN_18002eb10(param_1,param_2 + local_1f0 * 0x130,local_118);
        if ((local_1f8 == 0) && (lVar5 = FUN_180035220((longlong *)local_118), lVar5 != 0)) {
          lVar5 = FUN_180035220((longlong *)local_118);
          local_1b0[3] = (int)lVar5;
          local_164 = FUN_18003f950(param_1,(longlong *)(param_2 + 0x108 + local_1f0 * 0x130),
                                    *(int *)(param_2 + 0x104 + local_1f0 * 0x130),local_1b0[3]);
          if (local_164 != 0) {
            FUN_1800351b0(local_118);
            return local_164;
          }
          local_198 = 0;
          while (uVar6 = FUN_180035220((longlong *)local_118), local_198 < uVar6) {
            puVar7 = (undefined4 *)FUN_180035240((longlong *)local_118,local_198);
            *(undefined4 *)(*(longlong *)(param_2 + 0x108 + local_1f0 * 0x130) + local_198 * 4) =
                 *puVar7;
            local_198 = local_198 + 1;
          }
          *(int *)(param_2 + 0x104 + local_1f0 * 0x130) = local_1b0[3];
          local_1f8 = 0;
        }
        FUN_1800351b0(local_118);
      }
      else if (*(int *)(param_2 + 0x100 + local_1f0 * 0x130) == 1) {
        vector<>((undefined8 *)local_130);
        local_1f8 = FUN_18002ec20(param_1,param_2 + local_1f0 * 0x130,local_130);
        if ((local_1f8 == 0) && (lVar5 = FUN_180035220((longlong *)local_130), lVar5 != 0)) {
          lVar5 = FUN_180035220((longlong *)local_130);
          local_1a0 = (int)lVar5;
          local_15c = FUN_18003f950(param_1,(longlong *)(param_2 + 0x110 + local_1f0 * 0x130),
                                    *(int *)(param_2 + 0x104 + local_1f0 * 0x130),local_1a0);
          if (local_15c != 0) {
            FUN_1800351b0(local_130);
            return local_15c;
          }
          local_188 = 0;
          while (uVar6 = FUN_180035220((longlong *)local_130), local_188 < uVar6) {
            puVar7 = (undefined4 *)FUN_180035240((longlong *)local_130,local_188);
            *(undefined4 *)(*(longlong *)(param_2 + 0x110 + local_1f0 * 0x130) + local_188 * 4) =
                 *puVar7;
            local_188 = local_188 + 1;
          }
          *(int *)(param_2 + 0x104 + local_1f0 * 0x130) = local_1a0;
          local_1f8 = 0;
        }
        FUN_1800351b0(local_130);
      }
      else if (*(int *)(param_2 + 0x100 + local_1f0 * 0x130) == 2) {
        vector<>((undefined8 *)local_158);
        local_1f8 = FUN_18002ed30(param_1,param_2 + local_1f0 * 0x130,local_158);
        if ((local_1f8 == 0) && (lVar5 = FUN_1800047a0((longlong *)local_158), lVar5 != 0)) {
          lVar5 = FUN_1800047a0((longlong *)local_158);
          local_1b4 = (int)lVar5;
          local_168 = FUN_1800338d0(param_1,(longlong *)(param_2 + 0x118 + local_1f0 * 0x130),
                                    *(int *)(param_2 + 0x104 + local_1f0 * 0x130),local_1b4);
          if (local_168 != 0) {
            FUN_180004780(local_158);
            return local_168;
          }
          local_1c0 = 0;
          while (local_1f8 = 0, uVar6 = FUN_1800047a0((longlong *)local_158), local_1c0 < uVar6) {
            lVar5 = FUN_180035730((longlong *)local_158,local_1c0);
            uVar8 = FUN_180003ee0(lVar5);
            local_1dc = (uint)uVar8;
            local_178 = (longlong *)
                        (local_1c0 * 0x60 + *(longlong *)(param_2 + 0x118 + local_1f0 * 0x130));
            local_160 = FUN_18003fb20(param_1,local_178,(uint *)((longlong)local_178 + 0xc),
                                      local_1dc);
            if (local_160 != 0) {
              FUN_180004780(local_158);
              return local_160;
            }
            *(undefined4 *)(local_178 + 10) = 1;
            p_Var9 = (_String_val<std::_Simple_types<char>_> *)
                     FUN_180035730((longlong *)local_158,local_1c0);
            FUN_180003ec0(p_Var9);
            _snprintf_s((char *)*local_178,(longlong)(int)local_1dc,(longlong)(int)(local_1dc - 1),
                        "%s");
            *(uint *)(local_178 + 1) = local_1dc;
            local_1c0 = local_1c0 + 1;
          }
          *(int *)(param_2 + 0x104 + local_1f0 * 0x130) = local_1b4;
        }
        FUN_180004780(local_158);
      }
      else if (*(int *)(param_2 + 0x100 + local_1f0 * 0x130) == 4) {
        local_e8 = 0;
        puVar7 = &local_e0;
        for (lVar5 = 200; lVar5 != 0; lVar5 = lVar5 + -1) {
          *(undefined1 *)puVar7 = 0;
          puVar7 = (undefined4 *)((longlong)puVar7 + 1);
        }
        local_1b0[0] = 0;
        local_1f8 = FUN_18002f4b0(param_1,param_2 + local_1f0 * 0x130,&local_e8,local_1b0,param_4);
        if (local_1f8 == 0) {
          iVar4 = FUN_1800338d0(param_1,(longlong *)(param_2 + 0x118 + local_1f0 * 0x130),
                                *(int *)(param_2 + 0x104 + local_1f0 * 0x130),local_1b0[0]);
          if (iVar4 != 0) {
            return iVar4;
          }
          plVar3 = *(longlong **)(param_2 + 0x118 + local_1f0 * 0x130);
          if ((param_5 == '\0') && (-1 < param_4)) {
            if ((int)plVar3[10] == 1) {
              if (*plVar3 != 0) {
                local_100 = (void *)*plVar3;
                operator_delete__(local_100);
                *plVar3 = 0;
                *(undefined4 *)(plVar3 + 1) = 0;
              }
              *(undefined4 *)((longlong)plVar3 + 0xc) = 0;
            }
            *(undefined4 *)(plVar3 + 1) = local_e0;
            *(int *)((longlong)plVar3 + 0xc) = (int)plVar3[1];
            *plVar3 = local_e8;
            *(undefined4 *)(plVar3 + 10) = 0;
          }
          else {
            if ((int)plVar3[10] == 0) {
              *(undefined4 *)(plVar3 + 1) = 0;
              *(undefined4 *)((longlong)plVar3 + 0xc) = 0;
              *plVar3 = 0;
            }
            iVar4 = FUN_180033b10(param_1,local_db,plVar3,(uint *)((longlong)plVar3 + 0xc),
                                  (uint *)(plVar3 + 1));
            if (iVar4 != 0) {
              return iVar4;
            }
            *(undefined4 *)(plVar3 + 10) = 1;
          }
          local_1f8 = 0;
          plVar10 = plVar3 + 2;
          for (lVar5 = 0x40; lVar5 != 0; lVar5 = lVar5 + -1) {
            *(undefined1 *)plVar10 = 0;
            plVar10 = (longlong *)((longlong)plVar10 + 1);
          }
          memcpy_s(plVar3 + 2,0x40,local_db,0x40);
          *(undefined4 *)(param_2 + 0x104 + local_1f0 * 0x130) = 1;
        }
      }
      else if (*(int *)(param_2 + 0x100 + local_1f0 * 0x130) == 5) {
        local_140 = 0;
        local_1c4 = 0;
        local_1b8 = 0;
        local_1f8 = FUN_18002f530(param_1,param_2 + local_1f0 * 0x130,&local_140,&local_1c4,
                                  &local_1b8,param_4);
        if (local_1f8 == 0) {
          iVar4 = FUN_1800338d0(param_1,(longlong *)(param_2 + 0x118 + local_1f0 * 0x130),
                                *(int *)(param_2 + 0x104 + local_1f0 * 0x130),local_1b8);
          if (iVar4 != 0) {
            return iVar4;
          }
          local_170 = *(undefined8 **)(param_2 + 0x118 + local_1f0 * 0x130);
          *(undefined4 *)(local_170 + 1) = local_1c4;
          *(undefined4 *)((longlong)local_170 + 0xc) = local_1c4;
          *local_170 = local_140;
          *(undefined4 *)(local_170 + 10) = 0;
          *(undefined4 *)(param_2 + 0x104 + local_1f0 * 0x130) = 1;
          local_1f8 = 0;
        }
      }
      else if (*(int *)(param_2 + 0x100 + local_1f0 * 0x130) == 3) {
        local_138 = (void *)0x0;
        local_1e0 = 0;
        local_180[0] = 0;
        local_1f8 = FUN_18002f430(param_1,param_2 + local_1f0 * 0x130,&local_138,&local_1e0,
                                  local_180);
        if (local_1f8 == 0) {
          iVar4 = FUN_1800338d0(param_1,(longlong *)(param_2 + 0x118 + local_1f0 * 0x130),
                                *(int *)(param_2 + 0x104 + local_1f0 * 0x130),local_180[0]);
          if (iVar4 != 0) {
            return iVar4;
          }
          local_190 = *(longlong **)(param_2 + 0x118 + local_1f0 * 0x130);
          iVar4 = FUN_18003fb20(param_1,local_190,(uint *)((longlong)local_190 + 0xc),local_1e0);
          if (iVar4 != 0) {
            return iVar4;
          }
          *(undefined4 *)(local_190 + 10) = 1;
          memcpy_s((void *)*local_190,(longlong)(int)local_1e0,local_138,(longlong)(int)local_1e0);
          *(uint *)(local_190 + 1) = local_1e0;
          *(undefined4 *)(param_2 + 0x104 + local_1f0 * 0x130) = 1;
          local_1f8 = 0;
        }
      }
    }
    if (((local_1f8 == 0) && (*(int *)(param_2 + 0x100) == 4)) && (param_3 == 4)) {
      if (*(int **)(param_2 + 0x238) == (int *)0x0) {
        local_1f8 = -0x1fffffe8;
      }
      else {
        iVar4 = **(int **)(param_2 + 0x238);
        if (*(int **)(param_2 + 0x368) == (int *)0x0) {
          local_1f8 = -0x1fffffe8;
        }
        else {
          iVar1 = **(int **)(param_2 + 0x368);
          if (*(int **)(param_2 + 0x498) == (int *)0x0) {
            local_1f8 = -0x1fffffe8;
          }
          else {
            iVar2 = **(int **)(param_2 + 0x498);
            if ((*(longlong *)(param_2 + 0x118) != 0) && (**(longlong **)(param_2 + 0x118) != 0)) {
              if (iVar2 == 0x1080001) {
                if (iVar4 * iVar1 == *(int *)(*(longlong *)(param_2 + 0x118) + 8)) {
                  local_1b0[1] = 0;
                  local_1f8 = local_1b0[1];
                }
                else {
                  local_1b0[1] = -0x1fffffe8;
                  local_1f8 = local_1b0[1];
                }
              }
              else if (iVar2 == 0x2180014) {
                if (iVar4 * iVar1 * 3 == *(int *)(*(longlong *)(param_2 + 0x118) + 8)) {
                  local_1b0[2] = 0;
                  local_1f8 = local_1b0[2];
                }
                else {
                  local_1b0[2] = -0x1fffffe8;
                  local_1f8 = local_1b0[2];
                }
              }
            }
          }
        }
      }
    }
  }
  return local_1f8;
}

