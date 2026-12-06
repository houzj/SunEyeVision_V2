
void FUN_1805a7df0(longlong param_1,ulonglong *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lStackX_8;
  
  lVar1 = *(longlong *)(param_1 + 0x20);
  if (lVar1 != 0) {
    plVar2 = (longlong *)param_2[1];
    lStackX_8 = lVar1;
    if ((&lStackX_8 < plVar2) && (plVar3 = (longlong *)*param_2, plVar3 <= &lStackX_8)) {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((undefined8 *)param_2[1] != (undefined8 *)0x0) {
        *(undefined8 *)param_2[1] =
             *(undefined8 *)(*param_2 + ((longlong)&lStackX_8 - (longlong)plVar3 >> 3) * 8);
      }
    }
    else {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((longlong *)param_2[1] != (longlong *)0x0) {
        *(longlong *)param_2[1] = lVar1;
      }
    }
    param_2[1] = param_2[1] + 8;
  }
  lVar1 = *(longlong *)(param_1 + 0x30);
  if (lVar1 != 0) {
    plVar2 = (longlong *)param_2[1];
    lStackX_8 = lVar1;
    if ((&lStackX_8 < plVar2) && (plVar3 = (longlong *)*param_2, plVar3 <= &lStackX_8)) {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((undefined8 *)param_2[1] != (undefined8 *)0x0) {
        *(undefined8 *)param_2[1] =
             *(undefined8 *)(*param_2 + ((longlong)&lStackX_8 - (longlong)plVar3 >> 3) * 8);
      }
    }
    else {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((longlong *)param_2[1] != (longlong *)0x0) {
        *(longlong *)param_2[1] = lVar1;
      }
    }
    param_2[1] = param_2[1] + 8;
  }
  lVar1 = *(longlong *)(param_1 + 0x40);
  if (lVar1 != 0) {
    plVar2 = (longlong *)param_2[1];
    lStackX_8 = lVar1;
    if ((&lStackX_8 < plVar2) && (plVar3 = (longlong *)*param_2, plVar3 <= &lStackX_8)) {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((undefined8 *)param_2[1] != (undefined8 *)0x0) {
        *(undefined8 *)param_2[1] =
             *(undefined8 *)(*param_2 + ((longlong)&lStackX_8 - (longlong)plVar3 >> 3) * 8);
      }
    }
    else {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((longlong *)param_2[1] != (longlong *)0x0) {
        *(longlong *)param_2[1] = lVar1;
      }
    }
    param_2[1] = param_2[1] + 8;
  }
  lVar1 = *(longlong *)(param_1 + 0x50);
  if (lVar1 != 0) {
    plVar2 = (longlong *)param_2[1];
    lStackX_8 = lVar1;
    if ((&lStackX_8 < plVar2) && (plVar3 = (longlong *)*param_2, plVar3 <= &lStackX_8)) {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((undefined8 *)param_2[1] != (undefined8 *)0x0) {
        *(undefined8 *)param_2[1] =
             *(undefined8 *)(*param_2 + ((longlong)&lStackX_8 - (longlong)plVar3 >> 3) * 8);
      }
    }
    else {
      if (plVar2 == (longlong *)param_2[2]) {
        FUN_1805a99b0(param_2);
      }
      if ((longlong *)param_2[1] != (longlong *)0x0) {
        *(longlong *)param_2[1] = lVar1;
      }
    }
    param_2[1] = param_2[1] + 8;
    return;
  }
  return;
}

