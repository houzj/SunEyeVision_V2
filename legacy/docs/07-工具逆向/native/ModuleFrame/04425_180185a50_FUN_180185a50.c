
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180185a50(longlong *param_1,longlong *param_2)

{
  ulonglong uVar1;
  ulonglong *puVar2;
  undefined4 uVar3;
  code *pcVar4;
  longlong *plVar5;
  char cVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong extraout_RAX;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  longlong lVar12;
  uint *puVar13;
  ulonglong uVar14;
  undefined8 uVar15;
  longlong *plVar16;
  longlong *plVar17;
  longlong lVar18;
  ulonglong uVar19;
  ulonglong *puVar20;
  size_t _Size;
  longlong *plVar21;
  uint uVar22;
  bool bVar23;
  undefined1 auStack_1d8 [32];
  undefined1 *local_1b8;
  undefined8 local_1b0;
  undefined1 local_1a8;
  undefined1 local_1a7 [7];
  undefined8 local_1a0;
  longlong *local_198;
  ulonglong *local_190;
  ulonglong *puStack_188;
  ulonglong *local_180;
  undefined8 local_178;
  undefined1 local_170;
  undefined7 uStack_16f;
  undefined8 local_160;
  ulonglong local_158;
  undefined1 local_150;
  undefined7 uStack_14f;
  undefined8 local_140;
  ulonglong local_138;
  uint local_130;
  uint uStack_12c;
  uint uStack_128;
  uint uStack_124;
  undefined8 local_120;
  ulonglong local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  longlong local_100;
  ulonglong local_f8;
  undefined1 local_f0;
  undefined7 uStack_ef;
  undefined8 local_e0;
  ulonglong local_d8;
  longlong *local_b8 [2];
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  longlong *local_78 [3];
  ulonglong local_60;
  ulonglong local_40;
  
  local_178 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  uVar8 = 0;
  local_1a0 = local_1a0 & 0xffffffff00000000;
  local_198 = param_2;
  if (*(int *)(param_1[2] + 0x20) == 0) {
    local_138 = 0xf;
    local_140 = 0;
    local_150 = 0;
    FUN_180006300(&local_150,"Option must have a name.",0x18);
    local_1b8 = &local_150;
    uVar8 = FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
LAB_180185af4:
    if (0xf < local_138) {
      operator_delete((void *)CONCAT71(uStack_14f,local_150));
      uVar8 = extraout_RAX;
    }
    return uVar8 & 0xffffffffffffff00;
  }
  puVar10 = *(undefined8 **)(*(longlong *)(*(longlong *)(param_1[2] + 0x28) + 8) + 0x18);
  uVar14 = puVar10[2];
  if (0xf < (ulonglong)puVar10[3]) {
    puVar10 = (undefined8 *)*puVar10;
  }
  _Size = 0x14;
  if (uVar14 < 0x14) {
    _Size = uVar14;
  }
  if (_Size == 0) {
    uVar7 = 0;
  }
  else {
    uVar7 = memcmp(puVar10,"uninterpreted_option",_Size);
  }
  if (uVar7 == 0) {
    if (uVar14 < 0x14) {
      uVar7 = 0xffffffff;
    }
    else {
      uVar7 = (uint)(uVar14 != 0x14);
    }
  }
  if (uVar7 == 0) {
    local_138 = 0xf;
    local_140 = 0;
    local_150 = 0;
    FUN_180006300(&local_150,"Option must not use reserved name \"uninterpreted_option\".",0x39);
    local_1b8 = &local_150;
    uVar8 = FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
    goto LAB_180185af4;
  }
  plVar9 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_b8);
  FUN_180183db0((undefined8 *)*param_1,&local_130,*(undefined8 *)*param_1,
                *(undefined8 *)(*plVar9 + 8));
  if (local_130 == 1) {
    puVar10 = (undefined8 *)CONCAT44(uStack_124,uStack_128);
  }
  else {
    puVar10 = (undefined8 *)(**(code **)(*param_2 + 0xb0))(param_2,&local_98);
    puVar10 = (undefined8 *)*puVar10;
  }
  bVar23 = puVar10 == (undefined8 *)0x0;
  if (bVar23) {
    local_1a8 = 0;
    uVar11 = FUN_180193b80(local_78,3,
                           "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                           0x160b);
    local_1a0 = CONCAT44(local_1a0._4_4_,1);
    uVar11 = FUN_180193d70(uVar11,"CHECK failed: options_descriptor: ");
    FUN_180193ca0(&local_1a8,uVar11);
  }
  uVar7 = (uint)bVar23;
  if (bVar23) {
    uVar7 = 0;
    FUN_180193c40(local_78);
  }
  local_1a0 = 0;
  local_190 = (ulonglong *)0x0;
  puStack_188 = (ulonglong *)0x0;
  local_180 = (ulonglong *)0x0;
  local_f8 = 0xf;
  local_100 = 0;
  local_110 = 0;
  FUN_180006300(&local_110,&DAT_18021cf35,0);
  lVar12 = param_1[2];
  uVar14 = uVar8;
  if (0 < *(int *)(lVar12 + 0x20)) {
    local_b8[0] = (longlong *)0x0;
    do {
      plVar9 = local_b8[0];
      uVar11 = *(undefined8 *)
                (*(longlong *)(*(longlong *)(lVar12 + 0x28) + 8 + (longlong)local_b8[0]) + 0x18);
      if (local_100 != 0) {
        FUN_18001f5e0(&local_110,&DAT_18021dc78,1);
      }
      if (*(char *)(*(longlong *)(*(longlong *)(param_1[2] + 0x28) + 8 + (longlong)plVar9) + 0x20)
          == '\0') {
        FUN_18001f7a0(&local_110,uVar11,0,0xffffffffffffffff);
        uVar14 = FUN_1801837b0(puVar10,uVar11);
        local_1a0 = uVar14;
      }
      else {
        uVar11 = FUN_18016e4c0(&local_170,&DAT_18021d244,uVar11);
        uVar11 = FUN_18001f730(&local_f0,uVar11,&DAT_18020ca90);
        FUN_18001f7a0(&local_110,uVar11,0,0xffffffffffffffff);
        if (0xf < local_d8) {
          operator_delete((void *)CONCAT71(uStack_ef,local_f0));
        }
        local_d8 = 0xf;
        local_e0 = 0;
        local_f0 = 0;
        if (0xf < local_158) {
          operator_delete((void *)CONCAT71(uStack_16f,local_170));
        }
        plVar21 = (longlong *)*param_1;
        local_1b8 = (undefined1 *)((ulonglong)local_1b8 & 0xffffffff00000000);
        FUN_180187180(plVar21,&local_130);
        if (local_130 == 0) {
          plVar9 = local_b8[0];
          if (*(char *)(*plVar21 + 0x29) != '\0') {
            puVar13 = (uint *)FUN_180187750(plVar21,&local_150);
            local_130 = *puVar13;
            uStack_12c = puVar13[1];
            uStack_128 = puVar13[2];
            uStack_124 = puVar13[3];
            plVar9 = local_b8[0];
            if (local_130 != 0) goto LAB_180185db5;
          }
        }
        else {
LAB_180185db5:
          plVar9 = local_b8[0];
          if (local_130 == 2) {
            uVar14 = CONCAT44(uStack_124,uStack_128);
            local_1a0 = uVar14;
          }
        }
      }
      if (uVar14 == 0) {
        if (*(char *)(*(longlong *)*param_1 + 0x29) != '\0') {
LAB_18018605f:
          FUN_180177b90(param_1,param_1[2],local_198);
          uVar8 = 1;
          goto LAB_180186633;
        }
        if (((longlong *)*param_1)[0x18] == 0) {
          uVar11 = FUN_18016e4c0(local_78,"Option \"",&local_110);
          local_1b8 = (undefined1 *)FUN_18001f730(&local_170,uVar11,"\" unknown.");
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
          if (0xf < local_158) {
            operator_delete((void *)CONCAT71(uStack_16f,local_170));
          }
        }
        else {
          uVar11 = FUN_18008d0b0(&local_110,local_78,1);
          uVar15 = FUN_18016e4c0(&local_170,"Option \"",&local_110);
          uVar15 = FUN_18001f730(local_b8,uVar15,"\" is resolved to \"(");
          uVar15 = FUN_18016e480(&local_130,uVar15,*param_1 + 0xb0);
          uVar15 = FUN_18001f730(&local_98,uVar15,
                                 ")\", which is not defined. The innermost scope is searched first in name resolution. Consider using a leading \'.\'(i.e., \"(."
                                );
          uVar11 = FUN_18001f4b0(&local_150,uVar15,uVar11);
          local_1b8 = (undefined1 *)
                      FUN_18001f730(&local_f0,uVar11,"\") to start from the outermost scope.");
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
          if (0xf < local_d8) {
            operator_delete((void *)CONCAT71(uStack_ef,local_f0));
          }
          local_d8 = 0xf;
          local_e0 = 0;
          local_f0 = 0;
          if (0xf < local_138) {
            operator_delete((void *)CONCAT71(uStack_14f,local_150));
          }
          local_138 = 0xf;
          local_140 = 0;
          local_150 = 0;
          if (0xf < local_80) {
            operator_delete((void *)CONCAT71(uStack_97,local_98));
          }
          local_80 = 0xf;
          local_88 = 0;
          local_98 = 0;
          if (0xf < local_118) {
            operator_delete((void *)CONCAT44(uStack_12c,local_130));
          }
          local_118 = 0xf;
          local_120 = 0;
          local_130 = local_130 & 0xffffff00;
          if (0xf < local_a0) {
            operator_delete(local_b8[0]);
          }
          local_a0 = 0xf;
          local_a8 = 0;
          local_b8[0] = (longlong *)((ulonglong)local_b8[0] & 0xffffffffffffff00);
          if (0xf < local_158) {
            operator_delete((void *)CONCAT71(uStack_16f,local_170));
          }
        }
        local_158 = 0xf;
        local_160 = 0;
        local_170 = 0;
        uVar8 = 0;
        plVar9 = local_78[0];
        if (local_60 < 0x10) goto LAB_180186633;
        goto LAB_18018662d;
      }
      if (*(undefined8 **)(uVar14 + 0x50) != puVar10) {
        if (*(char *)(*(longlong *)(uVar14 + 0x50) + 0x28) == '\0') {
          uVar11 = FUN_18016e4c0(&local_170,"Option field \"",&local_110);
          uVar11 = FUN_18001f730(&local_130,uVar11,"\" is not a field or extension of message \"");
          uVar11 = FUN_18016e480(&local_150,uVar11,*puVar10);
          local_1b8 = (undefined1 *)FUN_18001f730(&local_f0,uVar11,&DAT_18020ce60);
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
          if (0xf < local_d8) {
            operator_delete((void *)CONCAT71(uStack_ef,local_f0));
          }
          local_d8 = 0xf;
          local_e0 = 0;
          local_f0 = 0;
          if (0xf < local_138) {
            operator_delete((void *)CONCAT71(uStack_14f,local_150));
          }
          local_138 = 0xf;
          local_140 = 0;
          local_150 = 0;
          if (0xf < local_118) {
            operator_delete((void *)CONCAT44(uStack_12c,local_130));
          }
          local_118 = 0xf;
          local_120 = 0;
          local_130 = local_130 & 0xffffff00;
          goto LAB_180185fc1;
        }
        goto LAB_18018605f;
      }
      if ((int)uVar8 < *(int *)(param_1[2] + 0x20) + -1) {
        if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(uVar14 + 0x3c) * 4) == 10) {
          if (*(int *)(uVar14 + 0x40) != 3) {
            if ((&local_1a0 < puStack_188) && (local_190 <= &local_1a0)) {
              lVar12 = (longlong)&local_1a0 - (longlong)local_190;
              if ((puStack_188 == local_180) &&
                 ((longlong)local_180 - (longlong)puStack_188 >> 3 == 0)) {
                lVar18 = (longlong)puStack_188 - (longlong)local_190 >> 3;
                if (lVar18 == 0x1fffffffffffffff) {
                  std::_Xlength_error("vector<T> too long");
                  pcVar4 = (code *)swi(3);
                  uVar8 = (*pcVar4)();
                  return uVar8;
                }
                uVar1 = lVar18 + 1;
                uVar19 = (longlong)local_180 - (longlong)local_190 >> 3;
                if (0x1fffffffffffffff - (uVar19 >> 1) < uVar19) {
                  uVar19 = 0;
                }
                else {
                  uVar19 = uVar19 + (uVar19 >> 1);
                }
                if (uVar19 < uVar1) {
                  uVar19 = uVar1;
                }
                FUN_18018f520(&local_190,uVar19);
              }
              if (puStack_188 != (ulonglong *)0x0) {
                *puStack_188 = local_190[lVar12 >> 3];
              }
            }
            else {
              if (puStack_188 == local_180) {
                FUN_18018fd90(&local_190,1);
              }
              if (puStack_188 != (ulonglong *)0x0) {
                *puStack_188 = uVar14;
              }
            }
            puStack_188 = puStack_188 + 1;
            puVar10 = *(undefined8 **)(uVar14 + 0x68);
            goto LAB_180185f28;
          }
          uVar11 = FUN_18016e4c0(&local_170,"Option field \"",&local_110);
          local_1b8 = (undefined1 *)
                      FUN_18001f730(&local_f0,uVar11,
                                    "\" is a repeated message. Repeated message options must be initialized using an aggregate value."
                                   );
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
          if (0xf < local_d8) {
            operator_delete((void *)CONCAT71(uStack_ef,local_f0));
          }
          local_d8 = 0xf;
          local_e0 = 0;
          local_f0 = 0;
        }
        else {
          uVar11 = FUN_18016e4c0(&local_170,"Option \"",&local_110);
          local_1b8 = (undefined1 *)
                      FUN_18001f730(&local_f0,uVar11,"\" is an atomic type, not a message.");
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],7);
          if (0xf < local_d8) {
            operator_delete((void *)CONCAT71(uStack_ef,local_f0));
          }
          local_d8 = 0xf;
          local_e0 = 0;
          local_f0 = 0;
        }
LAB_180185fc1:
        uVar8 = 0;
        if (local_158 < 0x10) goto LAB_180186633;
        plVar9 = (longlong *)CONCAT71(uStack_16f,local_170);
        goto LAB_18018662d;
      }
LAB_180185f28:
      uVar22 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar22;
      local_b8[0] = plVar9 + 1;
      lVar12 = param_1[2];
      param_2 = local_198;
    } while ((int)uVar22 < *(int *)(lVar12 + 0x20));
  }
  plVar21 = local_198;
  if (*(int *)(uVar14 + 0x40) != 3) {
    plVar9 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    puVar2 = puStack_188;
    puVar20 = local_190;
    plVar21 = local_198;
    local_1b0 = (**(code **)(*plVar9 + 8))(plVar9,local_198);
    local_1b8 = &local_110;
    cVar6 = FUN_1801829a0(param_1,puVar20,puVar2,uVar14);
    if (cVar6 == '\0') {
      uVar8 = 0;
      goto LAB_180186633;
    }
  }
  plVar16 = operator_new(8);
  plVar9 = (longlong *)0x0;
  if (plVar16 != (longlong *)0x0) {
    *plVar16 = 0;
    plVar9 = plVar16;
  }
  local_b8[0] = plVar9;
  cVar6 = FUN_180188c00(param_1,uVar14,plVar9);
  if (cVar6 == '\0') {
    uVar8 = 0;
  }
  else {
    bVar23 = puStack_188 == local_190;
    puVar20 = puStack_188;
    while (!bVar23) {
      plVar17 = operator_new(8);
      plVar16 = (longlong *)0x0;
      if (plVar17 != (longlong *)0x0) {
        *plVar17 = 0;
        plVar16 = plVar17;
      }
      puVar2 = puVar20 + -1;
      uVar8 = *puVar2;
      local_198 = plVar16;
      if (*(int *)(uVar8 + 0x3c) == 10) {
        uVar11 = FUN_1801a4e10(plVar16,*(undefined4 *)(uVar8 + 0x38));
        FUN_1801a5460(uVar11,plVar9);
      }
      else {
        if (*(int *)(uVar8 + 0x3c) != 0xb) {
          local_1a7[0] = 0;
          uVar11 = FUN_180193b80(&local_f0,3,
                                 "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc"
                                 ,0x1699);
          uVar3 = *(undefined4 *)(puVar20[-1] + 0x3c);
          uVar11 = FUN_180193d70(uVar11,"Invalid wire type for CPPTYPE_MESSAGE: ");
          uVar11 = FUN_180193ce0(uVar11,uVar3);
          FUN_180193ca0(local_1a7,uVar11);
          FUN_180193c40(&local_f0);
          if (plVar16 != (longlong *)0x0) {
            if (*plVar16 != 0) {
              FUN_1801a50f0(plVar16);
            }
            operator_delete(plVar16);
          }
          uVar8 = 0;
          goto LAB_180186617;
        }
        uVar11 = FUN_1801a4f10(plVar16,*(undefined4 *)(uVar8 + 0x38));
        FUN_1801d8fe0(&local_130,uVar11);
        FUN_1801a5b50(&local_170,&local_130);
        FUN_1801a20a0(plVar9,&local_170);
        uVar22 = uVar7;
        if ((char)local_158 != '\0') {
          local_1a8 = 0;
          uVar11 = FUN_180193b80(local_78,3,
                                 "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc"
                                 ,0x168c);
          uVar22 = uVar7 | 2;
          local_1a0 = CONCAT44(local_1a0._4_4_,uVar7) | 2;
          uVar11 = FUN_180193d70(uVar11,"CHECK failed: !out.HadError(): ");
          uVar11 = FUN_180193d70(uVar11,"Unexpected failure while serializing option submessage ");
          uVar11 = FUN_180193cb0(uVar11,&local_110);
          uVar11 = FUN_180193d70(uVar11,&DAT_18020ce60);
          FUN_180193ca0(&local_1a8,uVar11);
        }
        if ((uVar22 & 2) != 0) {
          uVar22 = uVar22 & 0xfffffffd;
          FUN_180193c40(local_78);
        }
        FUN_1801a5ca0(&local_170);
        FUN_1801d9020(&local_130);
        uVar7 = uVar22;
      }
      local_198 = (longlong *)0x0;
      plVar17 = plVar9;
      plVar5 = local_b8[0];
      if ((plVar16 != plVar9) && (plVar17 = plVar16, plVar5 = plVar16, plVar9 != (longlong *)0x0)) {
        if (*plVar9 != 0) {
          FUN_1801a50f0(plVar9);
        }
        operator_delete(plVar9);
      }
      local_b8[0] = plVar5;
      plVar9 = plVar17;
      puVar20 = puVar2;
      bVar23 = puVar2 == local_190;
    }
    plVar16 = (longlong *)(**(code **)(*plVar21 + 0xa8))(plVar21);
    uVar11 = (**(code **)(*plVar16 + 0x10))(plVar16,plVar21);
    FUN_1801a5460(uVar11,plVar9);
    uVar8 = 1;
  }
LAB_180186617:
  if (plVar9 != (longlong *)0x0) {
    if (*plVar9 != 0) {
      FUN_1801a50f0(plVar9);
    }
LAB_18018662d:
    operator_delete(plVar9);
  }
LAB_180186633:
  if (0xf < local_f8) {
    operator_delete((void *)CONCAT71(uStack_10f,local_110));
  }
  local_f8 = 0xf;
  local_100 = 0;
  local_110 = 0;
  if (local_190 == (ulonglong *)0x0) {
    return uVar8;
  }
  std::_Container_base0::_Orphan_all((_Container_base0 *)&local_190);
  operator_delete(local_190);
  return uVar8;
}

