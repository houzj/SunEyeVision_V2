
void FUN_18019c690(longlong param_1,longlong param_2,longlong param_3,int param_4,int param_5)

{
  undefined1 uVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  undefined4 uVar6;
  
  uVar6 = 0;
  lVar5 = (longlong)param_4;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,&DAT_18020fd54,
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,&DAT_18020fd54,
                  "Field is singular; the method requires a repeated field.",uVar6);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801e2ca0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4,param_5
                 );
    return;
  }
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
  case 1:
  case 8:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
    goto LAB_18019c751;
  case 2:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
    lVar4 = *(longlong *)(lVar4 + 8);
    break;
  case 3:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
LAB_18019c751:
    lVar4 = *(longlong *)(lVar4 + 8);
    uVar6 = *(undefined4 *)(lVar4 + 8 + lVar5 * 4);
    *(undefined4 *)(lVar4 + 8 + lVar5 * 4) = *(undefined4 *)(lVar4 + 8 + (longlong)param_5 * 4);
    *(undefined4 *)(lVar4 + 8 + (longlong)param_5 * 4) = uVar6;
    return;
  case 4:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
    lVar4 = *(longlong *)(lVar4 + 8);
    break;
  case 5:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
    lVar4 = *(longlong *)(lVar4 + 8);
    uVar3 = *(undefined8 *)(lVar4 + 8 + lVar5 * 8);
    *(undefined8 *)(lVar4 + 8 + lVar5 * 8) = *(undefined8 *)(lVar4 + 8 + (longlong)param_5 * 8);
    *(undefined8 *)(lVar4 + 8 + (longlong)param_5 * 8) = uVar3;
    return;
  case 6:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
    lVar4 = *(longlong *)(lVar4 + 8);
    uVar6 = *(undefined4 *)(lVar4 + 8 + lVar5 * 4);
    *(undefined4 *)(lVar4 + 8 + lVar5 * 4) = *(undefined4 *)(lVar4 + 8 + (longlong)param_5 * 4);
    *(undefined4 *)(lVar4 + 8 + (longlong)param_5 * 4) = uVar6;
    return;
  case 7:
    lVar4 = FUN_180194e30(param_1,param_2,param_3);
    lVar4 = *(longlong *)(lVar4 + 8);
    uVar1 = *(undefined1 *)(lVar5 + 8 + lVar4);
    *(undefined1 *)(lVar5 + 8 + lVar4) = *(undefined1 *)((longlong)param_5 + 8 + lVar4);
    *(undefined1 *)((longlong)param_5 + 8 + lVar4) = uVar1;
    return;
  case 9:
  case 10:
    cVar2 = FUN_180191e60(param_3);
    if (cVar2 == '\0') {
      lVar4 = FUN_180194e30(param_1,param_2,param_3);
    }
    else {
      uVar3 = FUN_180194e30(param_1,param_2,param_3);
      lVar4 = FUN_1801ab400(uVar3);
    }
    lVar4 = *(longlong *)(lVar4 + 0x10);
    break;
  default:
    goto switchD_18019c740_default;
  }
  uVar3 = *(undefined8 *)(lVar4 + 8 + lVar5 * 8);
  *(undefined8 *)(lVar4 + 8 + lVar5 * 8) = *(undefined8 *)(lVar4 + 8 + (longlong)param_5 * 8);
  *(undefined8 *)(lVar4 + 8 + (longlong)param_5 * 8) = uVar3;
switchD_18019c740_default:
  return;
}

