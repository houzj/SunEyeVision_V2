
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807312b0(longlong param_1,undefined8 param_2,longlong *param_3)

{
  byte *pbVar1;
  undefined1 uVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  int *piVar6;
  undefined8 *puVar7;
  char cVar8;
  undefined8 uVar9;
  longlong *plVar10;
  longlong *plVar11;
  ulonglong uVar12;
  uint uVar13;
  ulonglong uVar14;
  undefined1 auStack_a8 [32];
  longlong lStack_88;
  undefined8 *puStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined4 auStack_60 [2];
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined8 uStack_48;
  ulonglong uStack_40;
  
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar12 = 0;
  puStack_78 = (undefined8 *)((ulonglong)puStack_78 & 0xffffffff00000000);
  if (*(char *)((longlong)param_3 + 9) == '\0') {
    if ((*(byte *)((longlong)param_3 + 10) & 0xf) == 0) {
      uVar12 = (ulonglong)*(byte *)(param_3 + 1);
      switch(*(undefined4 *)(&UNK_180769320 + uVar12 * 4)) {
      case 1:
        lStack_88 = param_3[2];
        FUN_180734220(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 2:
        lStack_88 = param_3[2];
        FUN_180734c50(param_1,param_2,uVar12,*param_3);
        break;
      case 3:
        lStack_88 = param_3[2];
        FUN_180734220(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 4:
        lStack_88 = param_3[2];
        FUN_180734c50(param_1,param_2,uVar12,*param_3);
        break;
      case 5:
        lStack_88 = param_3[2];
        FUN_1807340a0(param_1,param_2,uVar12,*param_3);
        break;
      case 6:
        lStack_88 = param_3[2];
        FUN_180734160(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 7:
        lStack_88 = param_3[2];
        FUN_180733ff0(param_1,param_2,uVar12,(char)*param_3);
        break;
      case 8:
        lStack_88 = param_3[2];
        FUN_180734220(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 9:
        lVar4 = *param_3;
        uVar9 = FUN_180731f10(param_1,param_2,uVar12,param_3[2]);
        FUN_180577f30(uVar9,lVar4,0,0xffffffffffffffff);
        break;
      case 10:
        cVar8 = FUN_180731940(param_1,param_2,param_3[2],&puStack_78);
        puVar7 = puStack_78;
        if (cVar8 == '\0') {
          if ((*(byte *)((longlong)param_3 + 10) & 0xf0) == 0) {
            pbVar1 = (byte *)((longlong)puStack_78 + 10);
            lVar4 = *(longlong *)*puStack_78;
            if ((*(byte *)((longlong)puStack_78 + 10) & 0xf0) == 0) {
              (**(code **)(lVar4 + 0x48))((longlong *)*puStack_78,*param_3);
              *pbVar1 = *pbVar1 & 0xf0;
            }
            else {
              plVar11 = (longlong *)(**(code **)(lVar4 + 0x18))();
              (**(code **)(*plVar11 + 0x48))(plVar11,*param_3);
              *pbVar1 = *pbVar1 & 0xf0;
            }
          }
          else {
            pbVar1 = (byte *)((longlong)puStack_78 + 10);
            if ((*(byte *)((longlong)puStack_78 + 10) & 0xf0) == 0) {
              lVar4 = *(longlong *)*puStack_78;
              uVar9 = (**(code **)(*(longlong *)*param_3 + 0x10))();
              (**(code **)(lVar4 + 0x48))(*puVar7,uVar9);
              *pbVar1 = *pbVar1 & 0xf0;
            }
            else {
              (**(code **)(*(longlong *)*puStack_78 + 0x58))((longlong *)*puStack_78,*param_3);
              *pbVar1 = *pbVar1 & 0xf0;
            }
          }
        }
        else {
          *(char *)(puStack_78 + 1) = (char)param_3[1];
          pbVar1 = (byte *)((longlong)puStack_78 + 10);
          *(undefined1 *)((longlong)puStack_78 + 0xb) = *(undefined1 *)((longlong)param_3 + 0xb);
          *(undefined1 *)((longlong)puStack_78 + 9) = 0;
          if ((*(byte *)((longlong)param_3 + 10) & 0xf0) == 0) {
            *pbVar1 = *pbVar1 & 0xf;
            plVar11 = (longlong *)
                      (**(code **)(*(longlong *)*param_3 + 0x10))
                                ((longlong *)*param_3,*(undefined8 *)(param_1 + 0x10));
            *puVar7 = plVar11;
            (**(code **)(*plVar11 + 0x48))(plVar11,*param_3);
            *pbVar1 = *pbVar1 & 0xf0;
          }
          else {
            *pbVar1 = *pbVar1 & 0xf;
            *pbVar1 = *pbVar1 | 0x10;
            plVar11 = (longlong *)
                      (**(code **)(*(longlong *)*param_3 + 8))
                                ((longlong *)*param_3,*(undefined8 *)(param_1 + 0x10));
            *puVar7 = plVar11;
            (**(code **)(*plVar11 + 0x58))(plVar11,*param_3);
            *pbVar1 = *pbVar1 & 0xf0;
          }
        }
      }
    }
  }
  else {
    lVar4 = param_3[2];
    auStack_60[0] = (undefined4)param_2;
    puStack_78 = (undefined8 *)0x0;
    uStack_70 = 0;
    uStack_68 = 0;
    uStack_58 = 0;
    uStack_54 = 0;
    uStack_50 = 0;
    uStack_4c = 0;
    uStack_48 = 0;
    lStack_88 = FUN_18072e5c0(0,auStack_60);
    FUN_18072e8c0(param_1,&puStack_78,0,lStack_88 + 0x20);
    puVar7 = puStack_78;
    puStack_78[7] = lVar4;
    if ((char)uStack_70 != '\0') {
      *(char *)(puStack_78 + 6) = (char)param_3[1];
      uVar2 = *(undefined1 *)((longlong)param_3 + 0xb);
      *(undefined1 *)((longlong)puStack_78 + 0x31) = 1;
      *(undefined1 *)((longlong)puStack_78 + 0x33) = uVar2;
    }
    switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)*(byte *)(param_3 + 1) * 4)) {
    case 1:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072dec0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_180578590(puVar7[5],*param_3);
      break;
    case 2:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072dfc0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_1806bc650(puVar7[5],*param_3);
      break;
    case 3:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072df00(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_1806bc380(puVar7[5],*param_3);
      break;
    case 4:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072e000(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_1806bc740(puVar7[5],*param_3);
      break;
    case 5:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072df80(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_1806bc560(puVar7[5],*param_3);
      break;
    case 6:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072df40(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_1806bc470(puVar7[5],*param_3);
      break;
    case 7:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072e040(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_1806bc830(puVar7[5],*param_3);
      break;
    case 8:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072dec0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_180578590(puVar7[5],*param_3);
      break;
    case 9:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072e080(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      func_0x000180578560(puVar7[5],*param_3);
      break;
    case 10:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_18072bbf0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      lVar4 = *param_3;
      uVar14 = uVar12;
      if (0 < *(int *)(lVar4 + 8)) {
        do {
          lVar5 = puVar7[5];
          piVar6 = *(int **)(lVar5 + 0x10);
          plVar11 = *(longlong **)(uVar14 + 8 + *(longlong *)(lVar4 + 0x10));
          if (piVar6 == (int *)0x0) {
code_r0x00018073150f:
            plVar10 = (longlong *)
                      (**(code **)(*plVar11 + 0x10))(plVar11,*(undefined8 *)(param_1 + 0x10));
            func_0x00018072be50(puVar7[5],plVar10);
          }
          else {
            iVar3 = *(int *)(lVar5 + 8);
            if (*piVar6 <= iVar3) goto code_r0x00018073150f;
            plVar10 = *(longlong **)(piVar6 + (longlong)iVar3 * 2 + 2);
            *(int *)(lVar5 + 8) = iVar3 + 1;
            if (plVar10 == (longlong *)0x0) goto code_r0x00018073150f;
          }
          (**(code **)(*plVar10 + 0x48))(plVar10,plVar11);
          uVar13 = (int)uVar12 + 1;
          uVar12 = (ulonglong)uVar13;
          uVar14 = uVar14 + 8;
        } while ((int)uVar13 < *(int *)(lVar4 + 8));
      }
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

