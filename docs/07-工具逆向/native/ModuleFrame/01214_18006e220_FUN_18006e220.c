
void FUN_18006e220(longlong *param_1,undefined4 *param_2)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  undefined4 *puVar3;
  
  puVar3 = (undefined4 *)param_1[1];
  if ((param_2 < puVar3) && (puVar1 = (undefined4 *)*param_1, puVar1 <= param_2)) {
    if (puVar3 == (undefined4 *)param_1[2]) {
      FUN_18006e7d0(param_1);
    }
    param_2 = (undefined4 *)(*param_1 + (((longlong)param_2 - (longlong)puVar1) / 0x28) * 0x28);
    puVar3 = (undefined4 *)param_1[1];
    if (puVar3 == (undefined4 *)0x0) goto LAB_18006e2c7;
    uVar2 = *param_2;
  }
  else {
    if (puVar3 == (undefined4 *)param_1[2]) {
      FUN_18006e7d0(param_1);
    }
    puVar3 = (undefined4 *)param_1[1];
    if (puVar3 == (undefined4 *)0x0) goto LAB_18006e2c7;
    uVar2 = *param_2;
  }
  *puVar3 = uVar2;
  *(undefined8 *)(puVar3 + 8) = 0xf;
  *(undefined8 *)(puVar3 + 6) = 0;
  *(undefined1 *)(puVar3 + 2) = 0;
  FUN_18001f540(puVar3 + 2,param_2 + 2);
LAB_18006e2c7:
  param_1[1] = param_1[1] + 0x28;
  return;
}

