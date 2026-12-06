
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1
FUN_1801dfe30(undefined8 param_1,undefined4 param_2,char param_3,byte *param_4,longlong *param_5,
             longlong *param_6)

{
  byte *pbVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  uint uVar9;
  byte bVar10;
  undefined1 auStack_e8 [32];
  ulonglong local_c8;
  undefined8 local_c0;
  undefined8 local_b8;
  undefined1 local_b0 [8];
  ulonglong local_a8;
  char local_a0;
  ulonglong local_98;
  char local_90;
  undefined8 local_88;
  undefined1 local_80 [56];
  ulonglong local_48;
  
  local_88 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if (param_3 != '\0') {
    uVar9 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar9 = (uint)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      lVar5 = FUN_1801a6560(param_5,uVar9);
      uVar9 = (uint)lVar5;
      if (lVar5 < 0) {
        return 0;
      }
    }
    uVar3 = FUN_1801a6160(param_5,uVar9);
    local_a8 = CONCAT44(local_a8._4_4_,uVar3);
    switch(*param_4) {
    case 1:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 8) {
          cVar2 = FUN_1801a62b0(param_5,&local_98);
          if (cVar2 == '\0') {
            return 0;
          }
        }
        else {
          local_98 = *(ulonglong *)*param_5;
          *param_5 = (longlong)((ulonglong *)*param_5 + 1);
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = local_98;
        local_b8 = local_98;
        FUN_1801dca70(param_1,param_2,1,param_4[2]);
      }
      break;
    case 2:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 4) {
          cVar2 = FUN_1801a6250(param_5,&local_b8);
          if (cVar2 == '\0') {
            return 0;
          }
          uVar3 = (undefined4)local_b8;
        }
        else {
          uVar3 = *(undefined4 *)*param_5;
          local_b8 = CONCAT44(local_b8._4_4_,uVar3);
          *param_5 = (longlong)((undefined4 *)*param_5 + 1);
        }
        local_98 = CONCAT44(local_98._4_4_,uVar3);
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT44(local_c8._4_4_,uVar3);
        FUN_1801dcb80(param_1,param_2,2,param_4[2]);
      }
      break;
    case 3:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          local_c8 = (ulonglong)bVar10;
        }
        else {
          FUN_1801a6740(param_5,&local_98);
          local_c8 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        FUN_1801dcda0(param_1,param_2,3,param_4[2]);
      }
      break;
    case 4:
      iVar4 = FUN_1801a5cd0(param_5);
      while (0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          local_c8 = (ulonglong)bVar10;
        }
        else {
          FUN_1801a6740(param_5,&local_98);
          local_c8 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        FUN_1801dd220(param_1,param_2,4,param_4[2]);
        iVar4 = FUN_1801a5cd0(param_5);
      }
      break;
    case 5:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        bVar10 = 0;
        pbVar1 = (byte *)*param_5;
        if (pbVar1 < (byte *)param_5[1]) {
          bVar10 = *pbVar1;
          uVar9 = (uint)bVar10;
          if (0x7f < bVar10) goto LAB_1801dff17;
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
LAB_1801dff17:
          lVar5 = FUN_1801a6560(param_5,bVar10);
          uVar9 = (uint)lVar5;
          if (lVar5 < 0) {
            return 0;
          }
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT44(local_c8._4_4_,uVar9);
        FUN_1801dcc90(param_1,param_2,5,param_4[2]);
      }
      break;
    case 6:
      iVar4 = FUN_1801a5cd0(param_5);
      while (0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 8) {
          cVar2 = FUN_1801a62b0(param_5,&local_98);
          if (cVar2 == '\0') {
            return 0;
          }
        }
        else {
          local_98 = *(ulonglong *)*param_5;
          *param_5 = (longlong)((ulonglong *)*param_5 + 1);
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = local_98;
        FUN_1801dd220(param_1,param_2,6,param_4[2]);
        iVar4 = FUN_1801a5cd0(param_5);
      }
      break;
    case 7:
      iVar4 = FUN_1801a5cd0(param_5);
      while (0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 4) {
          cVar2 = FUN_1801a6250(param_5,&local_b8);
          if (cVar2 == '\0') {
            return 0;
          }
          uVar3 = (undefined4)local_b8;
        }
        else {
          uVar3 = *(undefined4 *)*param_5;
          local_b8._4_4_ = (undefined4)(local_b8 >> 0x20);
          local_b8 = CONCAT44(local_b8._4_4_,uVar3);
          *param_5 = (longlong)((undefined4 *)*param_5 + 1);
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT44(local_c8._4_4_,uVar3);
        FUN_1801dd110(param_1,param_2,7,param_4[2]);
        iVar4 = FUN_1801a5cd0(param_5);
      }
      break;
    case 8:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          uVar6 = (ulonglong)bVar10;
        }
        else {
          FUN_1801a6740(param_5,&local_98);
          uVar6 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT71(local_c8._1_7_,uVar6 != 0);
        FUN_1801dc960(param_1,param_2,8,param_4[2]);
      }
      break;
    case 9:
    case 10:
    case 0xb:
    case 0xc:
      local_b0[0] = 0;
      uVar7 = FUN_180193b80(local_80,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc"
                            ,0x4c5);
      uVar7 = FUN_180193d70(uVar7,"Non-primitive types can\'t be packed.");
      FUN_180193ca0(local_b0,uVar7);
      FUN_180193c40(local_80);
      break;
    case 0xd:
      iVar4 = FUN_1801a5cd0(param_5);
      while (0 < iVar4) {
        bVar10 = 0;
        pbVar1 = (byte *)*param_5;
        if (pbVar1 < (byte *)param_5[1]) {
          bVar10 = *pbVar1;
          uVar9 = (uint)bVar10;
          if (0x7f < bVar10) goto LAB_1801dffe3;
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
LAB_1801dffe3:
          lVar5 = FUN_1801a6560(param_5,bVar10);
          uVar9 = (uint)lVar5;
          if (lVar5 < 0) {
            return 0;
          }
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT44(local_c8._4_4_,uVar9);
        FUN_1801dd110(param_1,param_2,0xd,param_4[2]);
        iVar4 = FUN_1801a5cd0(param_5);
      }
      break;
    case 0xe:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        uVar6 = 0;
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
          uVar6 = FUN_1801a6560(param_5,uVar6);
          if ((longlong)uVar6 < 0) {
            return 0;
          }
        }
        cVar2 = (**(code **)(param_4 + 8))(*(undefined8 *)(param_4 + 0x10),uVar6 & 0xffffffff);
        if (cVar2 == '\0') {
          (**(code **)(*param_6 + 0x18))(param_6,param_2,uVar6 & 0xffffffff);
        }
        else {
          local_c0 = *(undefined8 *)(param_4 + 0x18);
          local_c8 = CONCAT44(local_c8._4_4_,(int)uVar6);
          FUN_1801dcc90(param_1,param_2,0xe,param_4[2]);
        }
      }
      break;
    case 0xf:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 4) {
          cVar2 = FUN_1801a6250(param_5,&local_b8);
          if (cVar2 == '\0') {
            return 0;
          }
          uVar3 = (undefined4)local_b8;
        }
        else {
          uVar3 = *(undefined4 *)*param_5;
          local_b8 = CONCAT44(local_b8._4_4_,uVar3);
          *param_5 = (longlong)((undefined4 *)*param_5 + 1);
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT44(local_c8._4_4_,uVar3);
        FUN_1801dcc90(param_1,param_2,0xf,param_4[2]);
      }
      break;
    case 0x10:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 8) {
          cVar2 = FUN_1801a62b0(param_5,&local_98);
          if (cVar2 == '\0') {
            return 0;
          }
        }
        else {
          local_98 = *(ulonglong *)*param_5;
          *param_5 = (longlong)((ulonglong *)*param_5 + 1);
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = local_98;
        FUN_1801dcda0(param_1,param_2,0x10,param_4[2]);
      }
      break;
    case 0x11:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        uVar6 = 0;
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
          uVar6 = FUN_1801a6560(param_5,uVar6);
          if ((longlong)uVar6 < 0) {
            return 0;
          }
        }
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        local_c8 = CONCAT44(local_c8._4_4_,(uint)(uVar6 >> 1) & 0x7fffffff ^ -((uint)uVar6 & 1));
        FUN_1801dcc90(param_1,param_2,0x11,param_4[2]);
      }
      break;
    case 0x12:
      while (iVar4 = FUN_1801a5cd0(param_5), 0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          uVar6 = (ulonglong)bVar10;
        }
        else {
          FUN_1801a6740(param_5,&local_98);
          uVar6 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        local_c8 = uVar6 >> 1 ^ -(ulonglong)((uint)uVar6 & 1);
        local_c0 = *(undefined8 *)(param_4 + 0x18);
        FUN_1801dcda0(param_1,param_2,0x12,param_4[2]);
      }
    }
    FUN_1801a6080(param_5,local_a8 & 0xffffffff);
    return 1;
  }
  switch(*param_4 - 1) {
  case 0:
    if ((int)param_5[1] - (int)*param_5 < 8) {
      cVar2 = FUN_1801a62b0(param_5,&local_a8);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_a8 = *(ulonglong *)*param_5;
      *param_5 = (longlong)((ulonglong *)*param_5 + 1);
    }
    local_c8 = *(ulonglong *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      FUN_1801e1e40(param_1,param_2,1,local_a8);
    }
    else {
      local_c0 = local_c8;
      local_c8 = local_a8;
      FUN_1801dca70();
    }
    break;
  case 1:
    if ((int)param_5[1] - (int)*param_5 < 4) {
      cVar2 = FUN_1801a6250(param_5,&local_a8);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_a8._0_4_ = *(undefined4 *)*param_5;
      *param_5 = (longlong)((undefined4 *)*param_5 + 1);
    }
    local_b8 = CONCAT44(local_b8._4_4_,(uint)local_a8);
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      local_c8 = local_c0;
      FUN_1801e1f00(param_1,param_2,2,(uint)local_a8);
    }
    else {
      local_c8 = CONCAT44(local_c8._4_4_,(uint)local_a8);
      FUN_1801dcb80();
    }
    break;
  case 2:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (*pbVar1 < 0x80)) {
      local_a8 = (ulonglong)*pbVar1;
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1801a6740(param_5,&local_a8);
      if (local_a0 == '\0') {
        return 0;
      }
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 3;
    if (param_4[1] != 0) {
      local_c8 = local_a8;
      FUN_1801dcda0();
      return 1;
    }
    goto LAB_1801e0655;
  case 3:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
      local_c8 = (ulonglong)bVar10;
    }
    else {
      FUN_1801a6740(param_5,&local_a8);
      local_c8 = local_a8;
      if (local_a0 == '\0') {
        return 0;
      }
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 4;
    if (param_4[1] != 0) {
      FUN_1801dd220();
      return 1;
    }
    goto LAB_1801e073b;
  case 4:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar6 = FUN_1801a6560(param_5,uVar6);
      if ((longlong)uVar6 < 0) {
        return 0;
      }
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 5;
    if (param_4[1] != 0) {
      local_c8 = CONCAT44(local_c8._4_4_,(int)uVar6);
      FUN_1801dcc90();
      return 1;
    }
    uVar6 = uVar6 & 0xffffffff;
    local_c8 = local_c0;
    goto LAB_1801e0c74;
  case 5:
    if ((int)param_5[1] - (int)*param_5 < 8) {
      cVar2 = FUN_1801a62b0(param_5,&local_a8);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_a8 = *(ulonglong *)*param_5;
      *param_5 = (longlong)((ulonglong *)*param_5 + 1);
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 6;
    if (param_4[1] != 0) {
      local_c8 = local_a8;
      FUN_1801dd220(param_1,param_2,6,param_4[2]);
      return 1;
    }
LAB_1801e073b:
    local_c8 = local_c0;
    FUN_1801e29f0(param_1,param_2,uVar7);
    break;
  case 6:
    if ((int)param_5[1] - (int)*param_5 < 4) {
      cVar2 = FUN_1801a6250(param_5,&local_b8);
      if (cVar2 == '\0') {
        return 0;
      }
      uVar3 = (undefined4)local_b8;
    }
    else {
      uVar3 = *(undefined4 *)*param_5;
      local_b8 = CONCAT44(local_b8._4_4_,uVar3);
      *param_5 = (longlong)((undefined4 *)*param_5 + 1);
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      local_c8 = local_c0;
      FUN_1801e1fc0(param_1,param_2,7);
    }
    else {
      local_c8 = CONCAT44(local_c8._4_4_,uVar3);
      FUN_1801dd110();
    }
    break;
  case 7:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (*pbVar1 < 0x80)) {
      local_a8 = (ulonglong)*pbVar1;
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1801a6740(param_5,&local_a8);
      if (local_a0 == '\0') {
        return 0;
      }
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      local_c8 = local_c0;
      FUN_1801e1d90(param_1,param_2,8);
    }
    else {
      local_c8 = CONCAT71(local_c8._1_7_,local_a8 != 0);
      FUN_1801dc960();
    }
    break;
  case 8:
    uVar7 = 9;
    goto LAB_1801e0bce;
  case 9:
    local_c8 = *(ulonglong *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      uVar7 = FUN_1801df810(param_1,param_2,10,*(undefined8 *)(param_4 + 8));
    }
    else {
      uVar7 = FUN_1801dceb0();
    }
    cVar2 = FUN_1801a1630(param_2,param_5,uVar7);
    goto joined_r0x0001801e0c70;
  case 10:
    local_c8 = *(ulonglong *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      uVar7 = FUN_1801df810(param_1,param_2,0xb,*(undefined8 *)(param_4 + 8));
    }
    else {
      uVar7 = FUN_1801dceb0();
    }
    cVar2 = FUN_1801a1690(param_5,uVar7);
joined_r0x0001801e0c70:
    if (cVar2 == '\0') {
      return 0;
    }
    break;
  case 0xb:
    uVar7 = 0xc;
LAB_1801e0bce:
    if (param_4[1] == 0) {
      uVar7 = FUN_1801dfcb0(param_1,param_2,uVar7,*(undefined8 *)(param_4 + 0x18));
    }
    else {
      uVar7 = FUN_1801dd020();
    }
    cVar2 = FUN_18019dfe0(param_5,uVar7);
    if (cVar2 == '\0') {
      return 0;
    }
    break;
  case 0xc:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1801a6560(param_5,uVar6);
      uVar6 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) {
        return 0;
      }
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    if (param_4[1] == 0) {
      local_c8 = local_c0;
      FUN_1801e1fc0(param_1,param_2,0xd,uVar6);
    }
    else {
      local_c8 = CONCAT44(local_c8._4_4_,(int)uVar6);
      FUN_1801dd110();
    }
    break;
  case 0xd:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1801a6560(param_5,uVar6);
      uVar6 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) {
        return 0;
      }
    }
    cVar2 = (**(code **)(param_4 + 8))(*(undefined8 *)(param_4 + 0x10),uVar6);
    if (cVar2 == '\0') {
      (**(code **)(*param_6 + 0x18))(param_6,param_2,uVar6);
    }
    else {
      local_c0 = *(undefined8 *)(param_4 + 0x18);
      if (param_4[1] == 0) {
        local_c8 = local_c0;
        FUN_1801e1fc0(param_1,param_2,0xe,uVar6);
      }
      else {
        local_c8 = CONCAT44(local_c8._4_4_,(int)uVar6);
        FUN_1801dcc90();
      }
    }
    break;
  case 0xe:
    if ((int)param_5[1] - (int)*param_5 < 4) {
      cVar2 = FUN_1801a6250(param_5,&local_a8);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_a8._0_4_ = *(uint *)*param_5;
      *param_5 = (longlong)((uint *)*param_5 + 1);
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 0xf;
    if (param_4[1] != 0) {
      local_c8 = CONCAT44(local_c8._4_4_,(uint)local_a8);
      FUN_1801dcc90(param_1,param_2,0xf,param_4[2]);
      return 1;
    }
    goto LAB_1801e07bd;
  case 0xf:
    if ((int)param_5[1] - (int)*param_5 < 8) {
      cVar2 = FUN_1801a62b0(param_5,&local_a8);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_a8 = *(ulonglong *)*param_5;
      *param_5 = (longlong)((ulonglong *)*param_5 + 1);
    }
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 0x10;
    if (param_4[1] != 0) {
      local_c8 = local_a8;
      FUN_1801dcda0(param_1,param_2,0x10,param_4[2]);
      return 1;
    }
    goto LAB_1801e0655;
  case 0x10:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1801a6560(param_5,uVar6);
      uVar6 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) {
        return 0;
      }
    }
    local_a8._0_4_ = (uint)(uVar6 >> 1) ^ -((uint)uVar6 & 1);
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 0x11;
    if (param_4[1] != 0) {
      local_c8 = CONCAT44(local_c8._4_4_,(uint)local_a8);
      FUN_1801dcc90(param_1,param_2,0x11,param_4[2]);
      return 1;
    }
LAB_1801e07bd:
    uVar6 = (ulonglong)(uint)local_a8;
    local_c8 = local_c0;
LAB_1801e0c74:
    FUN_1801e1fc0(param_1,param_2,uVar7,uVar6);
    break;
  case 0x11:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (*pbVar1 < 0x80)) {
      local_a8 = (ulonglong)*pbVar1;
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1801a6740(param_5,&local_a8);
      if (local_a0 == '\0') {
        return 0;
      }
    }
    local_c8 = local_a8 >> 1 ^ -(ulonglong)((uint)local_a8 & 1);
    local_c0 = *(undefined8 *)(param_4 + 0x18);
    uVar7 = 0x12;
    if (param_4[1] != 0) {
      FUN_1801dcda0(param_1,param_2,0x12,param_4[2]);
      return 1;
    }
LAB_1801e0655:
    local_c8 = local_c0;
    FUN_1801e29f0(param_1,param_2,uVar7);
  }
  return 1;
}

