
longlong FUN_18064bd30(longlong *param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  uVar1 = lVar3 + param_2;
  if ((ulonglong)puVar2[3] < uVar1) {
    (**(code **)*puVar2)(puVar2,uVar1);
  }
  puVar2[2] = uVar1;
  return puVar2[1] + lVar3 * 2;
}

