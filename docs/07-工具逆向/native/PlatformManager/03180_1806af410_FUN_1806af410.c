
void FUN_1806af410(longlong param_1,int param_2,longlong param_3,undefined8 *param_4,
                  undefined4 param_5)

{
  longlong lVar1;
  longlong lVar2;
  
  if (*(char *)(param_1 + 0x50) == '\0') {
    *(int *)(param_1 + 0x54) = param_2;
    lVar1 = *(longlong *)(&UNK_1807c8610 + (longlong)param_2 * 8);
    *(undefined1 *)(param_1 + 0x50) = 1;
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (*(char *)(lVar1 + lVar2) != '\0');
    FUN_1806aba90(param_1 + 0x58);
    *(undefined8 *)(param_1 + 100) = 0xffffffffffffffff;
    if ((param_3 != 0) && (param_4 != (undefined8 *)0x0)) {
      FUN_1806ae7f0(param_4,param_3,param_5);
      *(undefined8 *)(param_1 + 100) = *param_4;
    }
  }
  return;
}

