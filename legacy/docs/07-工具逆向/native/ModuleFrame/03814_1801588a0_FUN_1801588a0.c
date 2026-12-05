
undefined8 * FUN_1801588a0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  puVar3 = operator_new(0x18);
  if (puVar3 != (undefined8 *)0x0) {
    uVar1 = *param_2;
    uVar2 = param_2[1];
    *param_1 = puVar3;
    *puVar3 = spdlog::details::source_location_formatter::vftable;
    puVar3[1] = uVar1;
    puVar3[2] = uVar2;
    return param_1;
  }
  *param_1 = 0;
  return param_1;
}

