
undefined8 * FUN_180158410(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  puVar3 = operator_new(0x28);
  if (puVar3 != (undefined8 *)0x0) {
    uVar1 = *param_2;
    uVar2 = param_2[1];
    *param_1 = puVar3;
    *puVar3 = spdlog::details::z_formatter::vftable;
    puVar3[1] = uVar1;
    puVar3[2] = uVar2;
    puVar3[3] = 0;
    *(undefined4 *)(puVar3 + 4) = 0;
    return param_1;
  }
  *param_1 = 0;
  return param_1;
}

