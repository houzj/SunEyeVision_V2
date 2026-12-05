
longlong * FUN_18006e9f0(longlong *param_1,longlong *param_2,byte *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  
  uVar7 = (((((ulonglong)*param_3 ^ 0xcbf29ce484222325) * 0x100000001b3 ^ (ulonglong)param_3[1]) *
            0x100000001b3 ^ (ulonglong)param_3[2]) * 0x100000001b3 ^ (ulonglong)param_3[3]) *
          0x100000001b3;
  uVar7 = (uVar7 >> 0x20 ^ uVar7) & param_1[5];
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  lVar1 = param_1[2];
  puVar2 = (undefined8 *)*param_1;
  puVar3 = *(undefined8 **)(lVar1 + uVar7 * 0x10);
  puVar4 = *(undefined8 **)(lVar1 + uVar7 * 0x10);
  lVar1 = lVar1 + uVar7 * 0x10;
  while( true ) {
    puVar5 = puVar2;
    if (puVar3 != puVar2) {
      puVar5 = (undefined8 *)**(undefined8 **)(lVar1 + 8);
    }
    if (puVar4 == puVar5) goto LAB_18006eadc;
    puVar5 = puVar4;
    if (*(int *)(puVar4 + 2) == *(int *)param_3) break;
    puVar4 = (undefined8 *)*puVar4;
  }
  while( true ) {
    puVar6 = puVar2;
    if (puVar3 != puVar2) {
      puVar6 = (undefined8 *)**(undefined8 **)(lVar1 + 8);
    }
    if ((puVar5 == puVar6) || (*(int *)param_3 != *(int *)(puVar5 + 2))) break;
    puVar5 = (undefined8 *)*puVar5;
  }
  if (puVar4 != puVar5) {
    param_2[1] = (longlong)puVar5;
    *param_2 = (longlong)puVar4;
    return param_2;
  }
LAB_18006eadc:
  *param_2 = (longlong)puVar2;
  param_2[1] = (longlong)puVar2;
  return param_2;
}

