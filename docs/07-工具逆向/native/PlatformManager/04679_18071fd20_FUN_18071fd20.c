
undefined8 * FUN_18071fd20(longlong *param_1,ulonglong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong lStackX_8;
  ulonglong *apuStackX_18 [2];
  
  puVar1 = (undefined8 *)*param_1;
  puVar5 = puVar1;
  if (*(char *)((longlong)puVar1[1] + 0x19) == '\0') {
    puVar2 = (undefined8 *)puVar1[1];
    do {
      if ((ulonglong)puVar2[4] < *param_2) {
        puVar3 = (undefined8 *)puVar2[2];
      }
      else {
        puVar3 = (undefined8 *)*puVar2;
        puVar5 = puVar2;
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if ((puVar5 != puVar1) && ((ulonglong)puVar5[4] <= *param_2)) {
    return puVar5 + 5;
  }
  apuStackX_18[0] = param_2;
  lVar4 = FUN_18071ce70(param_1,0x18085d13d,apuStackX_18,&lStackX_8);
  FUN_18071d620(param_1,&lStackX_8,puVar5,lVar4 + 0x20,lVar4);
  return (undefined8 *)(lStackX_8 + 0x28);
}

