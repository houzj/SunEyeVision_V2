
undefined8 * FUN_180028550(undefined8 *param_1)

{
  char cVar1;
  void *pvVar2;
  char *pcVar3;
  
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[6] = 4;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0;
  *param_1 = YExcel::Workbook::BoundSheet::vftable;
  *(undefined4 *)(param_1 + 10) = 0;
  *(undefined2 *)((longlong)param_1 + 0x54) = 0;
  param_1[0xb] = 0;
  param_1[0xc] = 0;
  *(undefined2 *)(param_1 + 1) = 0x85;
  param_1[5] = 10;
  *(undefined1 *)(param_1 + 0xd) = 0;
  if ((void *)param_1[0xc] != (void *)0x0) {
    operator_delete__((void *)param_1[0xc]);
    param_1[0xc] = 0;
  }
  if ((void *)param_1[0xb] != (void *)0x0) {
    operator_delete__((void *)param_1[0xb]);
    param_1[0xb] = 0;
  }
  pvVar2 = operator_new(7);
  param_1[0xc] = pvVar2;
  pcVar3 = "Sheet1";
  do {
    cVar1 = *pcVar3;
    pcVar3[(longlong)pvVar2 + -0x18021da54] = cVar1;
    pcVar3 = pcVar3 + 1;
  } while (cVar1 != '\0');
  *(undefined1 *)(param_1 + 0xd) = 0;
  return param_1;
}

