
undefined8 * FUN_1806b4e40(undefined8 *param_1,ulonglong param_2)

{
  undefined8 *puStackX_8;
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  *param_1 = &UNK_1807edd80;
  *(undefined1 *)(param_1 + 9) = 1;
  puStackX_8 = param_1;
  FUN_1806b6c10();
  DeleteCriticalSection(param_1 + 4);
  FUN_1806b8b20(param_1 + 2,&puStackX_8,*(undefined8 *)param_1[2],(undefined8 *)param_1[2],uVar1);
  __3_YAXPEAX_Z(param_1[2]);
  if ((param_2 & 1) != 0) {
    __3_YAXPEAX_Z(param_1);
  }
  return param_1;
}

