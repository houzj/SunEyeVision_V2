
void FUN_1800f0fc0(longlong *param_1,undefined4 *param_2)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  longlong lVar5;
  
  puVar1 = (undefined4 *)param_1[1];
  if ((param_2 < puVar1) && ((undefined4 *)*param_1 <= param_2)) {
    lVar5 = (longlong)param_2 - *param_1;
    lVar5 = lVar5 / 6 + (lVar5 >> 0x3f);
    if (puVar1 == (undefined4 *)param_1[2]) {
      FUN_1800f1130(param_1);
    }
    puVar1 = (undefined4 *)(*param_1 + ((lVar5 >> 2) - (lVar5 >> 0x3f)) * 0x18);
    puVar2 = (undefined4 *)param_1[1];
    if (puVar2 == (undefined4 *)0x0) goto LAB_1800f108c;
    puVar3 = (undefined8 *)(puVar2 + 2);
    *puVar2 = *puVar1;
    puVar2[1] = puVar1[1];
    *puVar3 = 0;
    *(undefined8 *)(puVar2 + 4) = 0;
    lVar5 = *(longlong *)(puVar1 + 4);
    uVar4 = *(undefined8 *)(puVar1 + 2);
  }
  else {
    if (puVar1 == (undefined4 *)param_1[2]) {
      FUN_1800f1130(param_1);
    }
    puVar1 = (undefined4 *)param_1[1];
    if (puVar1 == (undefined4 *)0x0) goto LAB_1800f108c;
    puVar3 = (undefined8 *)(puVar1 + 2);
    *puVar1 = *param_2;
    puVar1[1] = param_2[1];
    *puVar3 = 0;
    *(undefined8 *)(puVar1 + 4) = 0;
    lVar5 = *(longlong *)(param_2 + 4);
    uVar4 = *(undefined8 *)(param_2 + 2);
  }
  if (lVar5 != 0) {
    LOCK();
    *(int *)(lVar5 + 8) = *(int *)(lVar5 + 8) + 1;
    UNLOCK();
  }
  FUN_180015c40(puVar3,uVar4);
LAB_1800f108c:
  param_1[1] = param_1[1] + 0x18;
  return;
}

