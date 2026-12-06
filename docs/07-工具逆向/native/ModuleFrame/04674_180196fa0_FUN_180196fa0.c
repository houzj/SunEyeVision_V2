
void FUN_180196fa0(longlong *param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  undefined1 *puVar2;
  undefined4 *puVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  
  if (*(longlong *)(param_3 + 0x50) != param_1[1]) {
    FUN_18019a780(param_1[1],param_3,"ClearField","Field does not match message type.",0);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    if (*(int *)(param_3 + 0x40) == 3) {
      switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
      case 1:
      case 8:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 2:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 3:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 4:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 5:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 6:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 7:
        puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
        *puVar3 = 0;
        return;
      case 9:
        uVar4 = FUN_180194e30(param_1,param_2,param_3);
        FUN_18000ded0(uVar4);
        return;
      case 10:
        cVar1 = FUN_180191e60(param_3);
        if (cVar1 == '\0') {
          uVar4 = FUN_180194e30(param_1,param_2,param_3);
        }
        else {
          uVar4 = FUN_180194e30(param_1,param_2,param_3);
          uVar4 = FUN_1801ab400(uVar4);
        }
        FUN_180194970(uVar4);
      }
    }
    else {
      lVar6 = *(longlong *)(param_3 + 0x58);
      if (lVar6 == 0) {
        cVar1 = FUN_180199130(param_1,param_2,param_3);
        if (cVar1 != '\0') {
          FUN_180196ec0(param_1,param_2,param_3);
          switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
          case 1:
            puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar3 = *(undefined4 *)(param_3 + 0x88);
            return;
          case 2:
            puVar8 = (undefined8 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar8 = *(undefined8 *)(param_3 + 0x88);
            return;
          case 3:
            puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar3 = *(undefined4 *)(param_3 + 0x88);
            return;
          case 4:
            puVar8 = (undefined8 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar8 = *(undefined8 *)(param_3 + 0x88);
            return;
          case 5:
            puVar8 = (undefined8 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar8 = *(undefined8 *)(param_3 + 0x88);
            return;
          case 6:
            puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar3 = *(undefined4 *)(param_3 + 0x88);
            return;
          case 7:
            puVar2 = (undefined1 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar2 = *(undefined1 *)(param_3 + 0x88);
            return;
          case 8:
            puVar3 = (undefined4 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar3 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
            return;
          case 9:
            puVar8 = (undefined8 *)FUN_1801949f0(param_1,param_3);
            uVar4 = FUN_180197b00(param_1,param_2);
            uVar5 = FUN_180194e30(param_1,param_2,param_3);
            FUN_1801977b0(uVar5,*puVar8,uVar4);
            return;
          case 10:
            if ((int)param_1[5] != -1) {
              puVar8 = (undefined8 *)FUN_180194e30(param_1,param_2,param_3);
                    /* WARNING: Could not recover jumptable at 0x000180197279. Too many branches */
                    /* WARNING: Treating indirect jump as call */
              (**(code **)(*(longlong *)*puVar8 + 0x30))();
              return;
            }
            lVar6 = FUN_180197b00();
            if (lVar6 == 0) {
              plVar7 = (longlong *)FUN_180194e30(param_1,param_2,param_3);
              puVar8 = (undefined8 *)*plVar7;
              if (puVar8 != (undefined8 *)0x0) {
                (**(code **)*puVar8)(puVar8,1);
              }
            }
            puVar8 = (undefined8 *)FUN_180194e30(param_1,param_2,param_3);
            *puVar8 = 0;
            return;
          }
        }
      }
      else if (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
                       (longlong)
                       (int)((lVar6 - *(longlong *)(*(longlong *)(lVar6 + 0x10) + 0x40)) / 0x30) * 4
                       ) == *(int *)(param_3 + 0x38)) {
                    /* WARNING: Could not recover jumptable at 0x00018019705c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(*param_1 + 0x40))(param_1,param_2);
        return;
      }
    }
    return;
  }
  FUN_1801dde80(*(int *)((longlong)param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
  return;
}

