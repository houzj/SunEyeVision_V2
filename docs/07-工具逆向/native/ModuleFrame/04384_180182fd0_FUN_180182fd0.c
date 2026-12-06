
undefined8 FUN_180182fd0(longlong param_1,longlong param_2,int param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  
  uVar5 = param_2 * 0xffff + (longlong)param_3 & *(ulonglong *)(param_1 + 0x128);
  if (*(ulonglong *)(param_1 + 0x130) <= uVar5) {
    uVar5 = uVar5 + (-1 - (*(ulonglong *)(param_1 + 0x128) >> 1));
  }
  lVar1 = *(longlong *)(param_1 + 0x110);
  puVar2 = *(undefined8 **)(param_1 + 0x100);
  puVar3 = *(undefined8 **)(lVar1 + uVar5 * 0x10);
  while( true ) {
    puVar6 = puVar2;
    if (*(undefined8 **)(lVar1 + uVar5 * 0x10) != puVar2) {
      puVar6 = (undefined8 *)**(undefined8 **)(lVar1 + uVar5 * 0x10 + 8);
    }
    puVar4 = puVar2;
    if (puVar3 == puVar6) goto LAB_180183070;
    if ((puVar3[2] == param_2) && (*(int *)(puVar3 + 3) == param_3)) break;
    puVar3 = (undefined8 *)*puVar3;
  }
  if ((param_2 != puVar3[2]) || (puVar4 = puVar3, param_3 != *(int *)(puVar3 + 3))) {
    puVar4 = puVar2;
  }
LAB_180183070:
  if (puVar4 != puVar2) {
    return puVar4[4];
  }
  return 0;
}

