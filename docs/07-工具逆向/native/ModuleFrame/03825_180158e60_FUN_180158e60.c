
undefined8 * FUN_180158e60(undefined8 *param_1,undefined1 *param_2)

{
  undefined1 uVar1;
  undefined8 *puVar2;
  
  puVar2 = operator_new(0x20);
  if (puVar2 != (undefined8 *)0x0) {
    uVar1 = *param_2;
    puVar2[1] = 0;
    *(undefined4 *)(puVar2 + 2) = 0;
    *param_1 = puVar2;
    *(undefined1 *)(puVar2 + 3) = uVar1;
    *puVar2 = spdlog::details::ch_formatter::vftable;
    return param_1;
  }
  *param_1 = 0;
  return param_1;
}

