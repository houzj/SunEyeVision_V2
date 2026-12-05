
void FUN_1800dbbe0(ulonglong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  puVar3 = (undefined8 *)param_1[1];
  if ((param_2 < puVar3) && (puVar1 = (undefined8 *)*param_1, puVar1 <= param_2)) {
    if (puVar3 == (undefined8 *)param_1[2]) {
      FUN_1800dbcc0(param_1);
    }
    param_2 = (undefined8 *)(*param_1 + (((longlong)param_2 - (longlong)puVar1) / 0x28) * 0x28);
    puVar3 = (undefined8 *)param_1[1];
    if (puVar3 == (undefined8 *)0x0) goto LAB_1800dbc88;
    uVar2 = *param_2;
  }
  else {
    if (puVar3 == (undefined8 *)param_1[2]) {
      FUN_1800dbcc0(param_1);
    }
    puVar3 = (undefined8 *)param_1[1];
    if (puVar3 == (undefined8 *)0x0) goto LAB_1800dbc88;
    uVar2 = *param_2;
  }
  *puVar3 = uVar2;
  puVar3[4] = 7;
  puVar3[3] = 0;
  *(undefined2 *)(puVar3 + 1) = 0;
  FUN_18003ee10(puVar3 + 1,param_2 + 1);
LAB_1800dbc88:
  param_1[1] = param_1[1] + 0x28;
  return;
}

