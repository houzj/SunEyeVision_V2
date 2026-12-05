
longlong * FUN_1806fffe0(longlong *param_1,longlong *param_2,undefined8 param_3)

{
  char cVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined1 auStackX_8 [8];
  
  uVar2 = FUN_1806fa5a0(auStackX_8,param_3);
  uVar2 = param_1[7] & uVar2;
  if ((ulonglong)param_1[8] <= uVar2) {
    uVar2 = uVar2 + (-1 - ((ulonglong)param_1[7] >> 1));
  }
  puVar4 = *(undefined8 **)(param_1[3] + uVar2 * 0x10);
  while( true ) {
    puVar3 = (undefined8 *)*param_1;
    if (*(undefined8 **)(param_1[3] + uVar2 * 0x10) != puVar3) {
      puVar3 = (undefined8 *)**(undefined8 **)(param_1[3] + 8 + uVar2 * 0x10);
    }
    if (puVar4 == puVar3) break;
    cVar1 = FUN_1806f9fe0(puVar4 + 2,param_3);
    if (cVar1 != '\0') {
      cVar1 = FUN_1806f9fe0(param_3,puVar4 + 2);
      if (cVar1 == '\0') {
        puVar4 = (undefined8 *)*param_1;
      }
code_r0x000180700093:
      *param_2 = (longlong)puVar4;
      return param_2;
    }
    puVar4 = (undefined8 *)*puVar4;
  }
  puVar4 = (undefined8 *)*param_1;
  goto code_r0x000180700093;
}

