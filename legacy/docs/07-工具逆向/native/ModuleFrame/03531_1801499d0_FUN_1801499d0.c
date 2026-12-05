
void FUN_1801499d0(longlong param_1,void *param_2,longlong param_3)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  
  puVar2 = *(undefined8 **)(param_1 + 0x18);
  lVar3 = puVar2[2];
  lVar4 = param_3 - (longlong)param_2 >> 1;
  uVar1 = lVar3 + lVar4;
  if ((ulonglong)puVar2[3] < uVar1) {
    (**(code **)*puVar2)(puVar2,uVar1);
  }
  puVar2[2] = uVar1;
  if (lVar4 != 0) {
    memmove((void *)(puVar2[1] + lVar3 * 2),param_2,lVar4 * 2);
  }
  *(undefined8 **)(param_1 + 0x18) = puVar2;
  return;
}

