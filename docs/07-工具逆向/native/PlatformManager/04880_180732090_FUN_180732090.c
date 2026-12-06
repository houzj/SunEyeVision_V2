
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180732090(undefined8 param_1,undefined4 param_2,char param_3,undefined1 *param_4,
                  longlong *param_5,longlong *param_6)

{
  byte *pbVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  byte bVar9;
  uint uVar10;
  undefined1 auStack_e8 [32];
  ulonglong uStack_c8;
  ulonglong uStack_c0;
  undefined8 uStack_b8;
  undefined1 auStack_b0 [8];
  ulonglong uStack_a8;
  char cStack_a0;
  ulonglong uStack_98;
  char cStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (param_3 != '\0') {
    uVar10 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar10 = (uint)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      lVar5 = FUN_1806f7de0(param_5,uVar10);
      uVar10 = (uint)lVar5;
      if (lVar5 < 0) goto code_r0x000180732edb;
    }
    uVar3 = func_0x0001806f79f0(param_5,uVar10);
    uStack_a8 = CONCAT44(uStack_a8._4_4_,uVar3);
    switch(*param_4) {
    case 1:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 8) {
          cVar2 = FUN_1806f7b40(param_5,&uStack_98);
          if (cVar2 == '\0') goto code_r0x000180732edb;
        }
        else {
          uStack_98 = *(ulonglong *)*param_5;
          *param_5 = (longlong)((ulonglong *)*param_5 + 1);
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = uStack_98;
        uStack_b8 = uStack_98;
        FUN_18072ec70(param_1,param_2,1,param_4[2]);
      }
      break;
    case 2:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 4) {
          cVar2 = FUN_1806f7ae0(param_5,&uStack_b8);
          if (cVar2 == '\0') goto code_r0x000180732edb;
          uVar3 = (undefined4)uStack_b8;
        }
        else {
          uVar3 = *(undefined4 *)*param_5;
          uStack_b8 = CONCAT44(uStack_b8._4_4_,uVar3);
          *param_5 = (longlong)((undefined4 *)*param_5 + 1);
        }
        uStack_98 = CONCAT44(uStack_98._4_4_,uVar3);
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar3);
        FUN_18072ed80(param_1,param_2,2,param_4[2]);
      }
      break;
    case 3:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          uVar6 = (ulonglong)bVar9;
        }
        else {
          FUN_1806f7fc0(param_5,&uStack_98);
          uVar6 = uStack_98;
          if (cStack_90 == '\0') goto code_r0x000180732edb;
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = uVar6;
        FUN_18072efa0(param_1,param_2,3,param_4[2]);
      }
      break;
    case 4:
      iVar4 = func_0x0001806f7580(param_5);
      while (0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          uVar6 = (ulonglong)bVar9;
        }
        else {
          FUN_1806f7fc0(param_5,&uStack_98);
          uVar6 = uStack_98;
          if (cStack_90 == '\0') goto code_r0x000180732edb;
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = uVar6;
        FUN_18072f420(param_1,param_2,4,param_4[2]);
        iVar4 = func_0x0001806f7580(param_5);
      }
      break;
    case 5:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        bVar9 = 0;
        pbVar1 = (byte *)*param_5;
        if (pbVar1 < (byte *)param_5[1]) {
          bVar9 = *pbVar1;
          uVar10 = (uint)bVar9;
          if (0x7f < bVar9) goto code_r0x000180732177;
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
code_r0x000180732177:
          lVar5 = FUN_1806f7de0(param_5,bVar9);
          uVar10 = (uint)lVar5;
          if (lVar5 < 0) goto code_r0x000180732edb;
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar10);
        FUN_18072ee90(param_1,param_2,5,param_4[2]);
      }
      break;
    case 6:
      iVar4 = func_0x0001806f7580(param_5);
      while (0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 8) {
          cVar2 = FUN_1806f7b40(param_5,&uStack_98);
          if (cVar2 == '\0') goto code_r0x000180732edb;
        }
        else {
          uStack_98 = *(ulonglong *)*param_5;
          *param_5 = (longlong)((ulonglong *)*param_5 + 1);
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = uStack_98;
        FUN_18072f420(param_1,param_2,6,param_4[2]);
        iVar4 = func_0x0001806f7580(param_5);
      }
      break;
    case 7:
      iVar4 = func_0x0001806f7580(param_5);
      while (0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 4) {
          cVar2 = FUN_1806f7ae0(param_5,&uStack_b8);
          if (cVar2 == '\0') goto code_r0x000180732edb;
          uVar3 = (undefined4)uStack_b8;
        }
        else {
          uVar3 = *(undefined4 *)*param_5;
          uStack_b8._4_4_ = (undefined4)(uStack_b8 >> 0x20);
          uStack_b8 = CONCAT44(uStack_b8._4_4_,uVar3);
          *param_5 = (longlong)((undefined4 *)*param_5 + 1);
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar3);
        FUN_18072f310(param_1,param_2,7,param_4[2]);
        iVar4 = func_0x0001806f7580(param_5);
      }
      break;
    case 8:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          uVar6 = (ulonglong)bVar9;
        }
        else {
          FUN_1806f7fc0(param_5,&uStack_98);
          uVar6 = uStack_98;
          if (cStack_90 == '\0') goto code_r0x000180732edb;
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT71(uStack_c8._1_7_,uVar6 != 0);
        FUN_18072eb60(param_1,param_2,8,param_4[2]);
      }
      break;
    case 9:
    case 10:
    case 0xb:
    case 0xc:
      auStack_b0[0] = 0;
      uVar7 = func_0x0001806e5510(auStack_80,3,&UNK_180772010,0x4c5);
      uVar7 = FUN_1806e5700(uVar7,&UNK_180771948);
      func_0x0001806e5630(auStack_b0,uVar7);
      FUN_1806e55d0(auStack_80);
      break;
    case 0xd:
      iVar4 = func_0x0001806f7580(param_5);
      while (0 < iVar4) {
        bVar9 = 0;
        pbVar1 = (byte *)*param_5;
        if (pbVar1 < (byte *)param_5[1]) {
          bVar9 = *pbVar1;
          uVar10 = (uint)bVar9;
          if (0x7f < bVar9) goto code_r0x000180732243;
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
code_r0x000180732243:
          lVar5 = FUN_1806f7de0(param_5,bVar9);
          uVar10 = (uint)lVar5;
          if (lVar5 < 0) goto code_r0x000180732edb;
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar10);
        FUN_18072f310(param_1,param_2,0xd,param_4[2]);
        iVar4 = func_0x0001806f7580(param_5);
      }
      break;
    case 0xe:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        uVar6 = 0;
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
          uVar6 = FUN_1806f7de0(param_5,uVar6);
          if ((longlong)uVar6 < 0) goto code_r0x000180732edb;
        }
        cVar2 = (**(code **)(param_4 + 8))(*(undefined8 *)(param_4 + 0x10),uVar6 & 0xffffffff);
        if (cVar2 == '\0') {
          (**(code **)(*param_6 + 0x18))(param_6,param_2,uVar6 & 0xffffffff);
        }
        else {
          uStack_c0 = *(ulonglong *)(param_4 + 0x18);
          uStack_c8 = CONCAT44(uStack_c8._4_4_,(int)uVar6);
          FUN_18072ee90(param_1,param_2,0xe,param_4[2]);
        }
      }
      break;
    case 0xf:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 4) {
          cVar2 = FUN_1806f7ae0(param_5,&uStack_b8);
          if (cVar2 == '\0') goto code_r0x000180732edb;
          uVar3 = (undefined4)uStack_b8;
        }
        else {
          uVar3 = *(undefined4 *)*param_5;
          uStack_b8 = CONCAT44(uStack_b8._4_4_,uVar3);
          *param_5 = (longlong)((undefined4 *)*param_5 + 1);
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar3);
        FUN_18072ee90(param_1,param_2,0xf,param_4[2]);
      }
      break;
    case 0x10:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        if ((int)param_5[1] - (int)*param_5 < 8) {
          cVar2 = FUN_1806f7b40(param_5,&uStack_98);
          if (cVar2 == '\0') goto code_r0x000180732edb;
        }
        else {
          uStack_98 = *(ulonglong *)*param_5;
          *param_5 = (longlong)((ulonglong *)*param_5 + 1);
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = uStack_98;
        FUN_18072efa0(param_1,param_2,0x10,param_4[2]);
      }
      break;
    case 0x11:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        uVar6 = 0;
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
        }
        else {
          uVar6 = FUN_1806f7de0(param_5,uVar6);
          if ((longlong)uVar6 < 0) goto code_r0x000180732edb;
        }
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        uStack_c8 = CONCAT44(uStack_c8._4_4_,(uint)(uVar6 >> 1) & 0x7fffffff ^ -((uint)uVar6 & 1));
        FUN_18072ee90(param_1,param_2,0x11,param_4[2]);
      }
      break;
    case 0x12:
      while (iVar4 = func_0x0001806f7580(param_5), 0 < iVar4) {
        pbVar1 = (byte *)*param_5;
        if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
          *param_5 = (longlong)(pbVar1 + 1);
          uVar6 = (ulonglong)bVar9;
        }
        else {
          FUN_1806f7fc0(param_5,&uStack_98);
          uVar6 = uStack_98;
          if (cStack_90 == '\0') goto code_r0x000180732edb;
        }
        uStack_c8 = uVar6 >> 1 ^ -(ulonglong)((uint)uVar6 & 1);
        uStack_c0 = *(ulonglong *)(param_4 + 0x18);
        FUN_18072efa0(param_1,param_2,0x12,param_4[2]);
      }
    }
    func_0x0001806f7910(param_5,uStack_a8 & 0xffffffff);
    goto code_r0x000180732edb;
  }
  switch(*param_4) {
  case 1:
    if ((int)param_5[1] - (int)*param_5 < 8) {
      cVar2 = FUN_1806f7b40(param_5,&uStack_a8);
      if (cVar2 == '\0') break;
    }
    else {
      uStack_a8 = *(ulonglong *)*param_5;
      *param_5 = (longlong)((ulonglong *)*param_5 + 1);
    }
    uStack_c8 = *(ulonglong *)(param_4 + 0x18);
    if (param_4[1] == '\0') {
      FUN_1807340a0(param_1,param_2,1,uStack_a8);
    }
    else {
      uStack_c0 = uStack_c8;
      uStack_c8 = uStack_a8;
      FUN_18072ec70();
    }
    break;
  case 2:
    if ((int)param_5[1] - (int)*param_5 < 4) {
      cVar2 = FUN_1806f7ae0(param_5,&uStack_a8);
      if (cVar2 == '\0') break;
      uVar3 = (uint)uStack_a8;
    }
    else {
      uVar3 = *(undefined4 *)*param_5;
      *param_5 = (longlong)((undefined4 *)*param_5 + 1);
    }
    uStack_b8 = CONCAT44(uStack_b8._4_4_,uVar3);
    if (param_4[1] == '\0') {
      uStack_c8 = *(ulonglong *)(param_4 + 0x18);
      FUN_180734160(param_1,param_2,2,uVar3);
    }
    else {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar3);
      uStack_c0 = *(ulonglong *)(param_4 + 0x18);
      FUN_18072ed80();
    }
    break;
  case 3:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
      uVar8 = (ulonglong)bVar9;
    }
    else {
      FUN_1806f7fc0(param_5,&uStack_a8);
      uVar8 = uStack_a8;
      if (cStack_a0 == '\0') break;
    }
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 3;
    if (param_4[1] != '\0') {
      uStack_c8 = uVar8;
      uStack_c0 = uVar6;
      FUN_18072efa0();
      break;
    }
    goto code_r0x0001807328b5;
  case 4:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
      uVar8 = (ulonglong)bVar9;
    }
    else {
      FUN_1806f7fc0(param_5,&uStack_a8);
      uVar8 = uStack_a8;
      if (cStack_a0 == '\0') break;
    }
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 4;
    if (param_4[1] != '\0') {
      uStack_c8 = uVar8;
      uStack_c0 = uVar6;
      FUN_18072f420();
      break;
    }
    goto code_r0x00018073299b;
  case 5:
    uVar8 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar8 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_5,uVar8);
      if ((longlong)uVar8 < 0) break;
    }
    uVar7 = 5;
    if (param_4[1] != '\0') {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,(int)uVar8);
      uStack_c0 = *(ulonglong *)(param_4 + 0x18);
      FUN_18072ee90();
      break;
    }
    uVar8 = uVar8 & 0xffffffff;
    uStack_c8 = *(ulonglong *)(param_4 + 0x18);
    goto code_r0x000180732ed4;
  case 6:
    if ((int)param_5[1] - (int)*param_5 < 8) {
      cVar2 = FUN_1806f7b40(param_5,&uStack_a8);
      if (cVar2 == '\0') break;
    }
    else {
      uStack_a8 = *(ulonglong *)*param_5;
      *param_5 = (longlong)((ulonglong *)*param_5 + 1);
    }
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 6;
    if (param_4[1] != '\0') {
      uStack_c8 = uStack_a8;
      uStack_c0 = uVar6;
      FUN_18072f420(param_1,param_2,6,param_4[2]);
      break;
    }
code_r0x00018073299b:
    uStack_c8 = uVar6;
    FUN_180734c50(param_1,param_2,uVar7);
    break;
  case 7:
    if ((int)param_5[1] - (int)*param_5 < 4) {
      cVar2 = FUN_1806f7ae0(param_5,&uStack_b8);
      if (cVar2 == '\0') break;
      uVar3 = (undefined4)uStack_b8;
    }
    else {
      uVar3 = *(undefined4 *)*param_5;
      uStack_b8 = CONCAT44(uStack_b8._4_4_,uVar3);
      *param_5 = (longlong)((undefined4 *)*param_5 + 1);
    }
    if (param_4[1] == '\0') {
      uStack_c8 = *(ulonglong *)(param_4 + 0x18);
      FUN_180734220(param_1,param_2,7);
    }
    else {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar3);
      uStack_c0 = *(ulonglong *)(param_4 + 0x18);
      FUN_18072f310();
    }
    break;
  case 8:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
      uVar6 = (ulonglong)bVar9;
    }
    else {
      FUN_1806f7fc0(param_5,&uStack_a8);
      uVar6 = uStack_a8;
      if (cStack_a0 == '\0') break;
    }
    if (param_4[1] == '\0') {
      uStack_c8 = *(ulonglong *)(param_4 + 0x18);
      FUN_180733ff0(param_1,param_2,8);
    }
    else {
      uStack_c8 = CONCAT71(uStack_c8._1_7_,uVar6 != 0);
      uStack_c0 = *(ulonglong *)(param_4 + 0x18);
      FUN_18072eb60();
    }
    break;
  case 9:
    uVar7 = 9;
    goto code_r0x000180732e2e;
  case 10:
    uStack_c8 = *(ulonglong *)(param_4 + 0x18);
    if (param_4[1] == '\0') {
      uVar7 = FUN_180731a70(param_1,param_2,10,*(undefined8 *)(param_4 + 8));
    }
    else {
      uVar7 = FUN_18072f0b0();
    }
    FUN_1806f2ea0(param_2,param_5,uVar7);
    break;
  case 0xb:
    uStack_c8 = *(ulonglong *)(param_4 + 0x18);
    if (param_4[1] == '\0') {
      uVar7 = FUN_180731a70(param_1,param_2,0xb,*(undefined8 *)(param_4 + 8));
    }
    else {
      uVar7 = FUN_18072f0b0();
    }
    FUN_1806f2f00(param_5,uVar7);
    break;
  case 0xc:
    uVar7 = 0xc;
code_r0x000180732e2e:
    if (param_4[1] == '\0') {
      uVar7 = FUN_180731f10(param_1,param_2,uVar7,*(undefined8 *)(param_4 + 0x18));
    }
    else {
      uVar7 = FUN_18072f220();
    }
    FUN_1806ef7b0(param_5,uVar7);
    break;
  case 0xd:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_5,uVar6);
      uVar6 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) break;
    }
    if (param_4[1] == '\0') {
      uStack_c8 = *(ulonglong *)(param_4 + 0x18);
      FUN_180734220(param_1,param_2,0xd,uVar6);
    }
    else {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,(int)uVar6);
      uStack_c0 = *(ulonglong *)(param_4 + 0x18);
      FUN_18072f310();
    }
    break;
  case 0xe:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_5,uVar6);
      uVar6 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) break;
    }
    cVar2 = (**(code **)(param_4 + 8))(*(undefined8 *)(param_4 + 0x10),uVar6);
    if (cVar2 == '\0') {
      (**(code **)(*param_6 + 0x18))(param_6,param_2,uVar6);
    }
    else if (param_4[1] == '\0') {
      uStack_c8 = *(ulonglong *)(param_4 + 0x18);
      FUN_180734220(param_1,param_2,0xe,uVar6);
    }
    else {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,(int)uVar6);
      uStack_c0 = *(ulonglong *)(param_4 + 0x18);
      FUN_18072ee90();
    }
    break;
  case 0xf:
    if ((int)param_5[1] - (int)*param_5 < 4) {
      cVar2 = FUN_1806f7ae0(param_5,&uStack_a8);
      if (cVar2 == '\0') break;
      uVar10 = (uint)uStack_a8;
    }
    else {
      uVar10 = *(uint *)*param_5;
      *param_5 = (longlong)((uint *)*param_5 + 1);
    }
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 0xf;
    if (param_4[1] != '\0') {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar10);
      uStack_c0 = uVar6;
      FUN_18072ee90(param_1,param_2,0xf,param_4[2]);
      break;
    }
    goto code_r0x000180732a1d;
  case 0x10:
    if ((int)param_5[1] - (int)*param_5 < 8) {
      cVar2 = FUN_1806f7b40(param_5,&uStack_a8);
      uVar8 = uStack_a8;
      if (cVar2 == '\0') break;
    }
    else {
      uVar8 = *(ulonglong *)*param_5;
      *param_5 = (longlong)((ulonglong *)*param_5 + 1);
    }
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 0x10;
    if (param_4[1] != '\0') {
      uStack_c8 = uVar8;
      uStack_c0 = uVar6;
      FUN_18072efa0(param_1,param_2,0x10,param_4[2]);
      break;
    }
    goto code_r0x0001807328b5;
  case 0x11:
    uVar6 = 0;
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (uVar6 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_5,uVar6);
      uVar6 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) break;
    }
    uVar10 = (uint)(uVar6 >> 1) ^ -((uint)uVar6 & 1);
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 0x11;
    if (param_4[1] != '\0') {
      uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar10);
      uStack_c0 = uVar6;
      FUN_18072ee90(param_1,param_2,0x11,param_4[2]);
      break;
    }
code_r0x000180732a1d:
    uVar8 = (ulonglong)uVar10;
    uStack_c8 = uVar6;
code_r0x000180732ed4:
    FUN_180734220(param_1,param_2,uVar7,uVar8);
    break;
  case 0x12:
    pbVar1 = (byte *)*param_5;
    if ((pbVar1 < (byte *)param_5[1]) && (bVar9 = *pbVar1, bVar9 < 0x80)) {
      *param_5 = (longlong)(pbVar1 + 1);
      uVar6 = (ulonglong)bVar9;
    }
    else {
      FUN_1806f7fc0(param_5,&uStack_a8);
      uVar6 = uStack_a8;
      if (cStack_a0 == '\0') break;
    }
    uStack_c8 = uVar6 >> 1 ^ -(ulonglong)((uint)uVar6 & 1);
    uVar6 = *(ulonglong *)(param_4 + 0x18);
    uVar7 = 0x12;
    if (param_4[1] != '\0') {
      uStack_c0 = uVar6;
      FUN_18072efa0(param_1,param_2,0x12,param_4[2]);
      break;
    }
code_r0x0001807328b5:
    uStack_c8 = uVar6;
    FUN_180734c50(param_1,param_2,uVar7);
  }
code_r0x000180732edb:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

