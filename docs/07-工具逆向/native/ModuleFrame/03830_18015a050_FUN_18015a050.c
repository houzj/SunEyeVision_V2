
undefined8 * FUN_18015a050(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  puVar1 = operator_new(0x38);
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[1] = 0;
    *(undefined4 *)(puVar1 + 2) = 0;
    *puVar1 = spdlog::details::aggregate_formatter::vftable;
    puVar1[6] = 0xf;
    puVar1[5] = 0;
    *(undefined1 *)(puVar1 + 3) = 0;
    *param_1 = puVar1;
    return param_1;
  }
  *param_1 = 0;
  return param_1;
}

