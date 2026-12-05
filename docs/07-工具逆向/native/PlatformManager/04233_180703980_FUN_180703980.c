
void FUN_180703980(undefined8 *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStackX_8 [8];
  
  iVar1 = 0;
  *param_1 = &UNK_18076b9c0;
  if ((longlong)(param_1[8] - param_1[7]) >> 3 != 0) {
    lVar2 = 0;
    do {
      func_0x000180745cac(*(undefined8 *)(lVar2 + param_1[7]));
      iVar1 = iVar1 + 1;
      lVar2 = lVar2 + 8;
    } while ((ulonglong)(longlong)iVar1 < (ulonglong)((longlong)(param_1[8] - param_1[7]) >> 3));
  }
  if (param_1[7] != 0) {
    func_0x000180745cac();
    param_1[7] = 0;
    param_1[8] = 0;
    param_1[9] = 0;
  }
  FUN_1806e30f0(param_1 + 5,auStackX_8,*(undefined8 *)param_1[5],(undefined8 *)param_1[5]);
  func_0x000180745cac(param_1[5]);
  FUN_1806e30f0(param_1 + 3,auStackX_8,*(undefined8 *)param_1[3],(undefined8 *)param_1[3]);
  func_0x000180745cac(param_1[3]);
  FUN_1806e30f0(param_1 + 1,auStackX_8,*(undefined8 *)param_1[1],(undefined8 *)param_1[1]);
  func_0x000180745cac(param_1[1]);
  *param_1 = &UNK_18076b990;
  return;
}

