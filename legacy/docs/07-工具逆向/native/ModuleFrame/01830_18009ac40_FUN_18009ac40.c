
longlong * FUN_18009ac40(longlong *param_1,longlong *param_2,byte *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  undefined8 *local_res8;
  
  uVar4 = (((((ulonglong)*param_3 ^ 0xcbf29ce484222325) * 0x100000001b3 ^ (ulonglong)param_3[1]) *
            0x100000001b3 ^ (ulonglong)param_3[2]) * 0x100000001b3 ^ (ulonglong)param_3[3]) *
          0x100000001b3;
  uVar4 = (uVar4 >> 0x20 ^ uVar4) & param_1[5];
  if ((ulonglong)param_1[6] <= uVar4) {
    uVar4 = uVar4 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  lVar1 = param_1[2];
  local_res8 = (undefined8 *)*param_1;
  puVar2 = *(undefined8 **)(lVar1 + uVar4 * 0x10);
  while( true ) {
    puVar3 = local_res8;
    if (*(undefined8 **)(lVar1 + uVar4 * 0x10) != local_res8) {
      puVar3 = (undefined8 *)**(undefined8 **)(lVar1 + uVar4 * 0x10 + 8);
    }
    if (puVar2 == puVar3) break;
    if (*(int *)(puVar2 + 2) == *(int *)param_3) {
      if (*(int *)param_3 == *(int *)(puVar2 + 2)) {
        local_res8 = puVar2;
      }
      *param_2 = (longlong)local_res8;
      return param_2;
    }
    puVar2 = (undefined8 *)*puVar2;
  }
  *param_2 = (longlong)local_res8;
  return param_2;
}

