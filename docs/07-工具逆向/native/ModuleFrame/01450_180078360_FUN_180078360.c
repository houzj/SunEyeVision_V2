
undefined8 *
FUN_180078360(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined1 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  puVar2 = (undefined8 *)*param_1;
  if (*(char *)((longlong)param_2 + 0x19) == '\0') {
    puVar1 = (undefined8 *)FUN_180073700(param_1,(longlong)param_2 + 0x1c);
    puVar1[1] = param_3;
    *(undefined1 *)(puVar1 + 3) = *(undefined1 *)(param_2 + 3);
    if (*(char *)((longlong)puVar2 + 0x19) != '\0') {
      puVar2 = puVar1;
    }
    uVar3 = FUN_180078360(param_1,*param_2,puVar1,param_4,puVar2,uVar3);
    *puVar1 = uVar3;
    uVar3 = FUN_180078360(param_1,param_2[2],puVar1,param_4);
    puVar1[2] = uVar3;
  }
  return puVar2;
}

