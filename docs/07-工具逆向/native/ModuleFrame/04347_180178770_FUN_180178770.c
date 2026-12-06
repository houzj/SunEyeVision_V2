
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180178770(longlong param_1,longlong param_2,undefined8 *param_3,undefined8 *param_4,
                  char param_5)

{
  int iVar1;
  ulonglong uVar2;
  uint uVar3;
  long lVar4;
  ulong uVar5;
  longlong lVar6;
  undefined8 uVar7;
  char *pcVar8;
  ulonglong uVar9;
  char *pcVar10;
  char *pcVar11;
  longlong *plVar12;
  undefined8 *_Buf1;
  undefined8 *puVar13;
  longlong *plVar14;
  ulonglong _Size;
  size_t sVar15;
  undefined4 uVar16;
  undefined1 auStack_2e8 [32];
  char *local_2c8;
  char **local_2c0;
  undefined8 *local_2b8;
  undefined8 *local_2b0;
  undefined8 *local_2a8;
  undefined8 *local_2a0;
  undefined8 *local_298;
  longlong *local_290;
  char *local_288;
  undefined8 *puStack_280;
  undefined8 local_278;
  char local_270;
  undefined7 uStack_26f;
  ulonglong local_260;
  ulonglong local_258;
  void *local_250;
  undefined4 local_248;
  undefined1 local_244 [4];
  undefined8 local_240;
  ulonglong local_238;
  void *local_220 [3];
  ulonglong local_208;
  longlong local_200;
  undefined4 local_1f8;
  undefined1 local_1f4 [36];
  undefined8 local_1d0;
  undefined4 local_1c8;
  undefined8 local_1a0;
  undefined4 local_198;
  undefined8 local_170;
  undefined4 local_168;
  undefined8 local_140;
  undefined4 local_138;
  undefined8 local_110;
  undefined4 local_108;
  undefined8 local_e0;
  undefined4 local_d8;
  undefined8 local_b0;
  undefined4 local_a8;
  longlong local_80;
  undefined4 local_78;
  ulonglong local_50;
  
  local_278 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_2e8;
  if (param_3 == (undefined8 *)0x0) {
    uVar7 = *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8);
  }
  else {
    uVar7 = param_3[1];
  }
  lVar6 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar7);
  if (*(longlong *)(lVar6 + 0x10) != 0) {
    FUN_18003b480(lVar6,1,0x2e);
  }
  FUN_18001f7a0(lVar6,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_18018c2d0(param_1,*(undefined8 *)(param_2 + 0x18),lVar6,param_2);
  uVar7 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  *param_4 = uVar7;
  param_4[1] = lVar6;
  param_4[6] = *(undefined8 *)(param_1 + 0x58);
  *(undefined4 *)(param_4 + 7) = *(undefined4 *)(param_2 + 0x20);
  *(char *)((longlong)param_4 + 0x44) = param_5;
  local_258 = 0xf;
  local_260 = 0;
  local_270 = '\0';
  FUN_180006470(&local_270,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  pcVar11 = (char *)CONCAT71(uStack_26f,local_270);
  pcVar10 = &local_270;
  if (0xf < local_258) {
    pcVar10 = pcVar11;
  }
  pcVar10 = pcVar10 + local_260;
  pcVar8 = &local_270;
  if (0xf < local_258) {
    pcVar8 = pcVar11;
  }
  if (pcVar8 != pcVar10) {
    do {
      if ((byte)(*pcVar8 + 0xbfU) < 0x1a) {
        *pcVar8 = *pcVar8 + ' ';
      }
      pcVar8 = pcVar8 + 1;
    } while (pcVar8 != pcVar10);
    pcVar11 = (char *)CONCAT71(uStack_26f,local_270);
  }
  uVar2 = local_260;
  puVar13 = *(undefined8 **)(param_2 + 0x18);
  uVar9 = puVar13[2];
  if (0xf < (ulonglong)puVar13[3]) {
    puVar13 = (undefined8 *)*puVar13;
  }
  pcVar10 = &local_270;
  if (0xf < local_258) {
    pcVar10 = pcVar11;
  }
  _Size = uVar9;
  if (local_260 < uVar9) {
    _Size = local_260;
  }
  if (_Size == 0) {
    uVar3 = 0;
  }
  else {
    uVar3 = memcmp(pcVar10,puVar13,_Size);
  }
  if (uVar3 == 0) {
    if (uVar2 < uVar9) {
      uVar3 = 0xffffffff;
    }
    else {
      uVar3 = (uint)(uVar2 != uVar9);
    }
  }
  if (uVar3 == 0) {
    uVar7 = *param_4;
  }
  else {
    uVar7 = FUN_180177f80(*(undefined8 *)(param_1 + 8),&local_270);
  }
  param_4[2] = uVar7;
  uVar7 = FUN_180189f30(&local_250,*(undefined8 *)(param_2 + 0x18),1);
  uVar7 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar7);
  param_4[3] = uVar7;
  if (0xf < local_238) {
    operator_delete(local_250);
  }
  if ((*(uint *)(param_2 + 0x10) >> 8 & 1) == 0) {
    *(undefined1 *)(param_4 + 4) = 0;
    uVar7 = param_4[3];
  }
  else {
    *(undefined1 *)(param_4 + 4) = 1;
    uVar7 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x48));
  }
  param_4[5] = uVar7;
  *(undefined4 *)((longlong)param_4 + 0x3c) = *(undefined4 *)(param_2 + 0x38);
  iVar1 = *(int *)(param_2 + 0x24);
  *(int *)(param_4 + 8) = iVar1;
  if ((*(char *)((longlong)param_4 + 0x44) != '\0') && (iVar1 == 2)) {
    local_2c8 = "Message extensions cannot have required fields.";
    FUN_1801765a0(param_1,param_4[1],param_2);
  }
  param_4[10] = 0;
  param_4[0xc] = 0;
  param_4[0xd] = 0;
  param_4[0xe] = 0;
  *(byte *)(param_4 + 0x10) = (byte)(*(uint *)(param_2 + 0x10) >> 6) & 1;
  if (((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) && (*(int *)(param_4 + 8) == 3)) {
    local_2c8 = "Repeated fields can\'t have default values.";
    FUN_1801765a0(param_1,param_4[1],param_2);
  }
  if ((*(uint *)(param_2 + 0x10) >> 3 & 1) == 0) goto switchD_180178a66_default;
  uVar3 = 0;
  if ((*(uint *)(param_2 + 0x10) >> 6 & 1) == 0) {
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)((longlong)param_4 + 0x3c) * 4)) {
    case 1:
    case 3:
    case 6:
      *(undefined4 *)(param_4 + 0x11) = 0;
      break;
    case 2:
    case 4:
    case 5:
    case 8:
      goto switchD_180178a66_caseD_8;
    case 7:
switchD_180179011_caseD_7:
      *(undefined1 *)(param_4 + 0x11) = 0;
      break;
    case 9:
      uVar7 = FUN_1800019f0();
      param_4[0x11] = uVar7;
    }
    goto switchD_180178a66_default;
  }
  local_288 = (char *)0x0;
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)((longlong)param_4 + 0x3c) * 4)) {
  case 1:
    pcVar11 = *(char **)(param_2 + 0x40);
    if (0xf < *(ulonglong *)(pcVar11 + 0x18)) {
      pcVar11 = *(char **)pcVar11;
    }
    lVar4 = strtol(pcVar11,&local_288,0);
    *(long *)(param_4 + 0x11) = lVar4;
    break;
  case 2:
    pcVar11 = *(char **)(param_2 + 0x40);
    if (0xf < *(ulonglong *)(pcVar11 + 0x18)) {
      pcVar11 = *(char **)pcVar11;
    }
    lVar6 = _strtoi64(pcVar11,&local_288,0);
    param_4[0x11] = lVar6;
    break;
  case 3:
    pcVar11 = *(char **)(param_2 + 0x40);
    if (0xf < *(ulonglong *)(pcVar11 + 0x18)) {
      pcVar11 = *(char **)pcVar11;
    }
    uVar5 = strtoul(pcVar11,&local_288,0);
    *(ulong *)(param_4 + 0x11) = uVar5;
    break;
  case 4:
    pcVar11 = *(char **)(param_2 + 0x40);
    if (0xf < *(ulonglong *)(pcVar11 + 0x18)) {
      pcVar11 = *(char **)pcVar11;
    }
    uVar9 = _strtoui64(pcVar11,&local_288,0);
    param_4[0x11] = uVar9;
    break;
  case 5:
    plVar14 = *(longlong **)(param_2 + 0x40);
    uVar9 = plVar14[2];
    plVar12 = plVar14;
    if (0xf < (ulonglong)plVar14[3]) {
      plVar12 = (longlong *)*plVar14;
    }
    sVar15 = 3;
    if (uVar9 < 3) {
      sVar15 = uVar9;
    }
    if (sVar15 != 0) {
      uVar3 = memcmp(plVar12,&DAT_18021cdbc,sVar15);
    }
    if (uVar3 == 0) {
      if (uVar9 < 3) {
        uVar3 = 0xffffffff;
      }
      else {
        uVar3 = (uint)(uVar9 != 3);
      }
    }
    if (uVar3 == 0) {
      param_4[0x11] = *(undefined8 *)_Inf_exref;
    }
    else {
      plVar12 = plVar14;
      if (0xf < (ulonglong)plVar14[3]) {
        plVar12 = (longlong *)*plVar14;
      }
      sVar15 = 4;
      if (uVar9 < 4) {
        sVar15 = uVar9;
      }
      if (sVar15 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = memcmp(plVar12,&DAT_18020d264,sVar15);
      }
      if (uVar3 == 0) {
        if (uVar9 < 4) {
          uVar3 = 0xffffffff;
        }
        else {
          uVar3 = (uint)(uVar9 != 4);
        }
      }
      if (uVar3 == 0) {
        param_4[0x11] =
             CONCAT44((uint)((ulonglong)*(undefined8 *)_Inf_exref >> 0x20) ^ _UNK_18023a7c4,
                      (uint)*(undefined8 *)_Inf_exref ^ _DAT_18023a7c0);
      }
      else {
        plVar12 = plVar14;
        if (0xf < (ulonglong)plVar14[3]) {
          plVar12 = (longlong *)*plVar14;
        }
        sVar15 = 3;
        if (uVar9 < 3) {
          sVar15 = uVar9;
        }
        if (sVar15 == 0) {
          uVar3 = 0;
        }
        else {
          uVar3 = memcmp(plVar12,&DAT_18021cdb4,sVar15);
        }
        if (uVar3 == 0) {
          if (uVar9 < 3) {
            uVar3 = 0xffffffff;
          }
          else {
            uVar3 = (uint)(uVar9 != 3);
          }
        }
        if (uVar3 != 0) {
          if (0xf < (ulonglong)plVar14[3]) {
            plVar14 = (longlong *)*plVar14;
          }
          uVar7 = FUN_1801d67e0(plVar14,&local_288);
          param_4[0x11] = uVar7;
          break;
        }
        param_4[0x11] = *(undefined8 *)_Nan_exref;
      }
    }
    goto switchD_180178a66_default;
  case 6:
    plVar14 = *(longlong **)(param_2 + 0x40);
    uVar9 = plVar14[2];
    plVar12 = plVar14;
    if (0xf < (ulonglong)plVar14[3]) {
      plVar12 = (longlong *)*plVar14;
    }
    sVar15 = 3;
    if (uVar9 < 3) {
      sVar15 = uVar9;
    }
    if (sVar15 != 0) {
      uVar3 = memcmp(plVar12,&DAT_18021cdbc,sVar15);
    }
    if (uVar3 == 0) {
      if (uVar9 < 3) {
        uVar3 = 0xffffffff;
      }
      else {
        uVar3 = (uint)(uVar9 != 3);
      }
    }
    if (uVar3 == 0) {
      *(undefined4 *)(param_4 + 0x11) = *(undefined4 *)_FInf_exref;
    }
    else {
      plVar12 = plVar14;
      if (0xf < (ulonglong)plVar14[3]) {
        plVar12 = (longlong *)*plVar14;
      }
      sVar15 = 4;
      if (uVar9 < 4) {
        sVar15 = uVar9;
      }
      if (sVar15 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = memcmp(plVar12,&DAT_18020d264,sVar15);
      }
      if (uVar3 == 0) {
        if (uVar9 < 4) {
          uVar3 = 0xffffffff;
        }
        else {
          uVar3 = (uint)(uVar9 != 4);
        }
      }
      if (uVar3 == 0) {
        *(uint *)(param_4 + 0x11) = *(uint *)_FInf_exref ^ _DAT_18020ecb0;
      }
      else {
        plVar12 = plVar14;
        if (0xf < (ulonglong)plVar14[3]) {
          plVar12 = (longlong *)*plVar14;
        }
        sVar15 = 3;
        if (uVar9 < 3) {
          sVar15 = uVar9;
        }
        if (sVar15 == 0) {
          uVar3 = 0;
        }
        else {
          uVar3 = memcmp(plVar12,&DAT_18021cdb4,sVar15);
        }
        if (uVar3 == 0) {
          if (uVar9 < 3) {
            uVar3 = 0xffffffff;
          }
          else {
            uVar3 = (uint)(uVar9 != 3);
          }
        }
        if (uVar3 != 0) {
          if (0xf < (ulonglong)plVar14[3]) {
            plVar14 = (longlong *)*plVar14;
          }
          FUN_1801d67e0(plVar14,&local_288);
          uVar16 = FUN_1801d68e0();
          *(undefined4 *)(param_4 + 0x11) = uVar16;
          break;
        }
        *(undefined4 *)(param_4 + 0x11) = *(undefined4 *)_FNan_exref;
      }
    }
    goto switchD_180178a66_default;
  case 7:
    puVar13 = *(undefined8 **)(param_2 + 0x40);
    uVar9 = puVar13[2];
    _Buf1 = puVar13;
    if (0xf < (ulonglong)puVar13[3]) {
      _Buf1 = (undefined8 *)*puVar13;
    }
    sVar15 = 4;
    if (uVar9 < 4) {
      sVar15 = uVar9;
    }
    if (sVar15 != 0) {
      uVar3 = memcmp(_Buf1,&DAT_18021cf30,sVar15);
    }
    if (uVar3 == 0) {
      if (uVar9 < 4) {
        uVar3 = 0xffffffff;
      }
      else {
        uVar3 = (uint)(uVar9 != 4);
      }
    }
    if (uVar3 != 0) {
      if (0xf < (ulonglong)puVar13[3]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      sVar15 = 5;
      if (uVar9 < 5) {
        sVar15 = uVar9;
      }
      if (sVar15 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = memcmp(puVar13,"false",sVar15);
      }
      if (uVar3 == 0) {
        if (uVar9 < 5) {
          uVar3 = 0xffffffff;
        }
        else {
          uVar3 = (uint)(uVar9 != 5);
        }
      }
      if (uVar3 == 0) goto switchD_180179011_caseD_7;
      local_2c8 = "Boolean default must be true or false.";
      FUN_1801765a0(param_1,param_4[1],param_2,4);
      break;
    }
    *(undefined1 *)(param_4 + 0x11) = 1;
    goto switchD_180178a66_default;
  case 8:
switchD_180178a66_caseD_8:
    param_4[0x11] = 0;
    goto switchD_180178a66_default;
  case 9:
    if (*(int *)((longlong)param_4 + 0x3c) == 0xc) {
      uVar7 = FUN_1801b04d0(&local_250);
      uVar7 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar7);
      param_4[0x11] = uVar7;
      if (0xf < local_238) {
        operator_delete(local_250);
      }
    }
    else {
      uVar7 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x40));
      param_4[0x11] = uVar7;
    }
    break;
  case 10:
    local_2c8 = "Messages can\'t have default values.";
    FUN_1801765a0(param_1,param_4[1],param_2,4);
    *(undefined1 *)(param_4 + 0x10) = 0;
    break;
  default:
    goto switchD_180178a66_default;
  }
  if ((local_288 != (char *)0x0) &&
     ((*(longlong *)(*(longlong *)(param_2 + 0x40) + 0x10) == 0 || (*local_288 != '\0')))) {
    uVar7 = FUN_18016e4c0(local_220,"Couldn\'t parse default value \"");
    local_2c8 = (char *)FUN_18001f730(&local_250,uVar7,&DAT_18020ce60);
    FUN_180176450(param_1,param_4[1],param_2,4);
    if (0xf < local_238) {
      operator_delete(local_250);
    }
    local_238 = 0xf;
    local_240 = 0;
    local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
    if (0xf < local_208) {
      operator_delete(local_220[0]);
    }
  }
switchD_180178a66_default:
  iVar1 = *(int *)(param_4 + 7);
  if (iVar1 < 1) {
    local_2c8 = "Field numbers must be positive integers.";
    FUN_1801765a0(param_1,param_4[1],param_2,1);
LAB_180179323:
    if (param_5 == '\0') goto LAB_18017938b;
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) == 0) {
      local_2c8 = "FieldDescriptorProto.extendee not set for extension field.";
      FUN_1801765a0(param_1,param_4[1],param_2,3);
    }
    param_4[0xc] = param_3;
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      local_2c8 = "FieldDescriptorProto.oneof_index should not be set for extensions.";
      FUN_1801765a0(param_1,param_4[1],param_2,9);
    }
  }
  else {
    if ((param_5 != '\0') || (iVar1 < 0x20000000)) {
      if ((18999 < iVar1) && (iVar1 < 20000)) {
        local_250 = (void *)FUN_1801af530(19999,local_244);
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (*(char *)((longlong)local_250 + lVar6) != '\0');
        local_248 = (undefined4)lVar6;
        local_200 = FUN_1801af530(19000,local_1f4);
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (*(char *)(local_200 + lVar6) != '\0');
        local_1f8 = (undefined4)lVar6;
        local_80 = 0;
        local_78 = 0xffffffff;
        local_e0 = 0;
        local_d8 = 0xffffffff;
        local_140 = 0;
        local_138 = 0xffffffff;
        local_1a0 = 0;
        local_198 = 0xffffffff;
        local_110 = 0;
        local_108 = 0xffffffff;
        local_b0 = 0;
        local_a8 = 0xffffffff;
        local_170 = 0;
        local_168 = 0xffffffff;
        local_1d0 = 0;
        local_1c8 = 0xffffffff;
        local_290 = &local_80;
        local_298 = &local_e0;
        local_2a0 = &local_140;
        local_2a8 = &local_1a0;
        local_2b0 = &local_110;
        local_2b8 = &local_b0;
        local_2c0 = (char **)&local_170;
        local_2c8 = (char *)&local_1d0;
        local_2c8 = (char *)FUN_1801d9b20(local_220,
                                          "Field numbers $0 through $1 are reserved for the protocol buffer library implementation."
                                          ,&local_200,&local_250);
        FUN_180176450(param_1,param_4[1],param_2,1);
        if (0xf < local_208) {
          operator_delete(local_220[0]);
        }
      }
      goto LAB_180179323;
    }
    local_250 = (void *)FUN_1801af530(0x1fffffff,local_244);
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (*(char *)((longlong)local_250 + lVar6) != '\0');
    local_248 = (undefined4)lVar6;
    local_200 = 0;
    local_1f8 = 0xffffffff;
    local_1d0 = 0;
    local_1c8 = 0xffffffff;
    local_170 = 0;
    local_168 = 0xffffffff;
    local_b0 = 0;
    local_a8 = 0xffffffff;
    local_110 = 0;
    local_108 = 0xffffffff;
    local_1a0 = 0;
    local_198 = 0xffffffff;
    local_140 = 0;
    local_138 = 0xffffffff;
    local_e0 = 0;
    local_d8 = 0xffffffff;
    local_80 = 0;
    local_78 = 0xffffffff;
    local_290 = &local_200;
    local_298 = &local_1d0;
    local_2a0 = &local_170;
    local_2a8 = &local_b0;
    local_2b0 = &local_110;
    local_2b8 = &local_1a0;
    local_2c0 = (char **)&local_140;
    local_2c8 = (char *)&local_e0;
    local_2c8 = (char *)FUN_1801d9b20(local_220,"Field numbers cannot be greater than $0.",
                                      &local_250,&local_80);
    FUN_180176450(param_1,param_4[1],param_2,1);
    if (0xf < local_208) {
      operator_delete(local_220[0]);
    }
LAB_18017938b:
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      local_2c8 = "FieldDescriptorProto.extendee set for non-extension field.";
      FUN_1801765a0(param_1,param_4[1],param_2,3);
    }
    param_4[10] = param_3;
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      iVar1 = *(int *)(param_2 + 0x3c);
      if ((-1 < iVar1) && (iVar1 < *(int *)(param_3 + 7))) {
        param_4[0xb] = (longlong)iVar1 * 0x30 + param_3[8];
        goto LAB_180179544;
      }
      plVar14 = (longlong *)*param_3;
      local_250 = plVar14;
      if (0xf < (ulonglong)plVar14[3]) {
        local_250 = (void *)*plVar14;
      }
      local_248 = (undefined4)plVar14[2];
      local_200 = FUN_1801af530((longlong)iVar1,local_1f4);
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (*(char *)(local_200 + lVar6) != '\0');
      local_1f8 = (undefined4)lVar6;
      local_80 = 0;
      local_78 = 0xffffffff;
      local_e0 = 0;
      local_d8 = 0xffffffff;
      local_140 = 0;
      local_138 = 0xffffffff;
      local_1a0 = 0;
      local_198 = 0xffffffff;
      local_110 = 0;
      local_108 = 0xffffffff;
      local_b0 = 0;
      local_a8 = 0xffffffff;
      local_170 = 0;
      local_168 = 0xffffffff;
      local_1d0 = 0;
      local_1c8 = 0xffffffff;
      local_290 = &local_80;
      local_298 = &local_e0;
      local_2a0 = &local_140;
      local_2a8 = &local_1a0;
      local_2b0 = &local_110;
      local_2b8 = &local_b0;
      local_2c0 = (char **)&local_170;
      local_2c8 = (char *)&local_1d0;
      local_2c8 = (char *)FUN_1801d9b20(local_220,
                                        "FieldDescriptorProto.oneof_index $0 is out of range for type \"$1\"."
                                        ,&local_200,&local_250);
      FUN_180176450(param_1,param_4[1],param_2,9);
      if (0xf < local_208) {
        operator_delete(local_220[0]);
      }
    }
  }
  param_4[0xb] = 0;
LAB_180179544:
  if ((*(uint *)(param_2 + 0x10) >> 9 & 1) == 0) {
    param_4[0xf] = 0;
  }
  else {
    lVar6 = *(longlong *)(param_2 + 0x50);
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(DAT_1802b18d8 + 0x50);
    }
    local_2c8 = (char *)param_4;
    FUN_18016f520(param_1,param_4[1],param_4[1],lVar6);
  }
  local_288 = (char *)CONCAT44(local_288._4_4_,2);
  local_2c0 = &local_288;
  local_2c8 = (char *)param_2;
  puStack_280 = param_4;
  FUN_180177400(param_1,param_4[1],param_3,*param_4);
  if (0xf < local_258) {
    operator_delete((void *)CONCAT71(uStack_26f,local_270));
  }
  return;
}

