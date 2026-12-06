
void FUN_1805fbdb0(longlong *param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined1 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  
  lVar3 = 0;
  if (param_1[2] == 0) {
    if (*param_1 == 0) {
      puVar2 = (undefined1 *)__2_YAPEAX_K_Z();
      if (puVar2 != (undefined1 *)0x0) {
        *puVar2 = 0;
        uVar4 = param_1[5];
        *param_1 = (longlong)puVar2;
        param_1[1] = (longlong)puVar2;
        goto code_r0x0001805fbe20;
      }
      *param_1 = 0;
      param_1[1] = 0;
    }
    uVar4 = param_1[5];
  }
  else {
    lVar5 = param_1[4] - param_1[2];
    uVar4 = lVar5 + (lVar5 + 1U >> 1);
  }
code_r0x0001805fbe20:
  lVar5 = param_1[3] - param_1[2];
  uVar1 = lVar5 + param_2;
  if (uVar4 < uVar1) {
    uVar4 = uVar1;
  }
  if (uVar4 == 0) {
    free();
  }
  else {
    lVar3 = realloc(param_1[2],uVar4);
  }
  param_1[2] = lVar3;
  param_1[3] = lVar3 + lVar5;
  param_1[4] = lVar3 + uVar4;
  return;
}

