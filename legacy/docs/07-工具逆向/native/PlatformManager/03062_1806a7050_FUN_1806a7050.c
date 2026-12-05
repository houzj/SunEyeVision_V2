
void FUN_1806a7050(undefined8 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  *param_1 = &UNK_1807ebdb0;
  if ((param_1[0x12] != 0) && (*(undefined8 **)param_1[3] == param_1 + 0x10)) {
    lVar1 = param_1[0xd];
    lVar2 = param_1[0xe];
    *(longlong *)param_1[3] = lVar1;
    *(longlong *)param_1[7] = lVar1;
    *(int *)param_1[10] = (int)(lVar2 - lVar1 >> 1);
  }
  if (*(char *)(param_1 + 0x11) != '\0') {
    FUN_1806a7ec0(param_1);
  }
                    /* WARNING: Could not recover jumptable at 0x0001806a70b5. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __1__basic_streambuf__WU__char_traits__W_std___std__UEAA_XZ(param_1);
  return;
}

