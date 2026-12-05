
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801df050(longlong param_1,undefined8 param_2,longlong *param_3)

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
  longlong local_88;
  undefined8 *local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  undefined4 local_60 [2];
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined8 local_48;
  ulonglong local_40;
  
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar12 = 0;
  local_78 = (undefined8 *)((ulonglong)local_78 & 0xffffffff00000000);
  if (*(char *)((longlong)param_3 + 9) == '\0') {
    if ((*(byte *)((longlong)param_3 + 10) & 0xf) == 0) {
      uVar12 = (ulonglong)*(byte *)(param_3 + 1);
      switch(*(undefined4 *)(&DAT_180210640 + uVar12 * 4)) {
      case 1:
        local_88 = param_3[2];
        FUN_1801e1fc0(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 2:
        local_88 = param_3[2];
        FUN_1801e29f0(param_1,param_2,uVar12,*param_3);
        break;
      case 3:
        local_88 = param_3[2];
        FUN_1801e1fc0(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 4:
        local_88 = param_3[2];
        FUN_1801e29f0(param_1,param_2,uVar12,*param_3);
        break;
      case 5:
        local_88 = param_3[2];
        FUN_1801e1e40(param_1,param_2,uVar12,*param_3);
        break;
      case 6:
        local_88 = param_3[2];
        FUN_1801e1f00(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 7:
        local_88 = param_3[2];
        FUN_1801e1d90(param_1,param_2,uVar12,(char)*param_3);
        break;
      case 8:
        local_88 = param_3[2];
        FUN_1801e1fc0(param_1,param_2,uVar12,(int)*param_3);
        break;
      case 9:
        lVar4 = *param_3;
        uVar9 = FUN_1801dfcb0(param_1,param_2,uVar12,param_3[2]);
        FUN_180006470(uVar9,lVar4,0,0xffffffffffffffff);
        break;
      case 10:
        cVar8 = FUN_1801df6e0(param_1,param_2,param_3[2],&local_78);
        puVar7 = local_78;
        if (cVar8 == '\0') {
          if ((*(byte *)((longlong)param_3 + 10) & 0xf0) == 0) {
            pbVar1 = (byte *)((longlong)local_78 + 10);
            lVar4 = *(longlong *)*local_78;
            if ((*(byte *)((longlong)local_78 + 10) & 0xf0) == 0) {
              (**(code **)(lVar4 + 0x48))((longlong *)*local_78,*param_3);
              *pbVar1 = *pbVar1 & 0xf0;
            }
            else {
              plVar11 = (longlong *)(**(code **)(lVar4 + 0x18))();
              (**(code **)(*plVar11 + 0x48))(plVar11,*param_3);
              *pbVar1 = *pbVar1 & 0xf0;
            }
          }
          else {
            pbVar1 = (byte *)((longlong)local_78 + 10);
            if ((*(byte *)((longlong)local_78 + 10) & 0xf0) == 0) {
              lVar4 = *(longlong *)*local_78;
              uVar9 = (**(code **)(*(longlong *)*param_3 + 0x10))();
              (**(code **)(lVar4 + 0x48))(*puVar7,uVar9);
              *pbVar1 = *pbVar1 & 0xf0;
            }
            else {
              (**(code **)(*(longlong *)*local_78 + 0x58))((longlong *)*local_78,*param_3);
              *pbVar1 = *pbVar1 & 0xf0;
            }
          }
        }
        else {
          *(char *)(local_78 + 1) = (char)param_3[1];
          pbVar1 = (byte *)((longlong)local_78 + 10);
          *(undefined1 *)((longlong)local_78 + 0xb) = *(undefined1 *)((longlong)param_3 + 0xb);
          *(undefined1 *)((longlong)local_78 + 9) = 0;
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
    local_60[0] = (undefined4)param_2;
    local_78 = (undefined8 *)0x0;
    uStack_70 = 0;
    local_68 = 0;
    local_58 = 0;
    uStack_54 = 0;
    uStack_50 = 0;
    uStack_4c = 0;
    local_48 = 0;
    local_88 = FUN_1801dc3c0(0,local_60);
    FUN_1801dc6c0(param_1,&local_78,0,local_88 + 0x20);
    puVar7 = local_78;
    local_78[7] = lVar4;
    if ((char)uStack_70 != '\0') {
      *(char *)(local_78 + 6) = (char)param_3[1];
      uVar2 = *(undefined1 *)((longlong)param_3 + 0xb);
      *(undefined1 *)((longlong)local_78 + 0x31) = 1;
      *(undefined1 *)((longlong)local_78 + 0x33) = uVar2;
    }
    switch(*(undefined4 *)(&DAT_180210640 + (ulonglong)*(byte *)(param_3 + 1) * 4)) {
    case 1:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbcc0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18000df50(puVar7[5],*param_3);
      break;
    case 2:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbdc0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18016abe0(puVar7[5],*param_3);
      break;
    case 3:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbd00(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18016aaf0(puVar7[5],*param_3);
      break;
    case 4:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbe00(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18016acd0(puVar7[5],*param_3);
      break;
    case 5:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbd80(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18000e040(puVar7[5],*param_3);
      break;
    case 6:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbd40(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18000df50(puVar7[5],*param_3);
      break;
    case 7:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbe40(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18016adc0(puVar7[5],*param_3);
      break;
    case 8:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbcc0(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      FUN_18000df50(puVar7[5],*param_3);
      break;
    case 9:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801dbe80(*(undefined8 *)(param_1 + 0x10));
        puVar7[5] = uVar9;
      }
      thunk_FUN_18000ed90(puVar7[5],*param_3);
      break;
    case 10:
      if ((char)uStack_70 != '\0') {
        uVar9 = FUN_1801d9fc0(*(undefined8 *)(param_1 + 0x10));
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
LAB_1801df2af:
            plVar10 = (longlong *)
                      (**(code **)(*plVar11 + 0x10))(plVar11,*(undefined8 *)(param_1 + 0x10));
            FUN_1801da190(puVar7[5],plVar10);
          }
          else {
            iVar3 = *(int *)(lVar5 + 8);
            if (*piVar6 <= iVar3) goto LAB_1801df2af;
            plVar10 = *(longlong **)(piVar6 + (longlong)iVar3 * 2 + 2);
            *(int *)(lVar5 + 8) = iVar3 + 1;
            if (plVar10 == (longlong *)0x0) goto LAB_1801df2af;
          }
          (**(code **)(*plVar10 + 0x48))(plVar10,plVar11);
          uVar13 = (int)uVar12 + 1;
          uVar12 = (ulonglong)uVar13;
          uVar14 = uVar14 + 8;
        } while ((int)uVar13 < *(int *)(lVar4 + 8));
      }
    }
  }
  return;
}

