
void FUN_1805fdf10(longlong *param_1)

{
  longlong lVar1;
  undefined1 *puVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong lVar5;
  ulonglong uVar6;
  
  lVar4 = 0;
  if (param_1[2] == 0) {
    if (*param_1 == 0) {
      puVar2 = (undefined1 *)__2_YAPEAX_K_Z();
      if (puVar2 != (undefined1 *)0x0) {
        *puVar2 = 0;
        uVar6 = param_1[5];
        *param_1 = (longlong)puVar2;
        param_1[1] = (longlong)puVar2;
        goto code_r0x0001805fdf77;
      }
      *param_1 = 0;
      param_1[1] = 0;
    }
    uVar6 = param_1[5];
  }
  else {
    lVar5 = param_1[4] - param_1[2];
    uVar6 = lVar5 + (lVar5 + 1U >> 1);
  }
code_r0x0001805fdf77:
  lVar5 = param_1[3];
  lVar1 = param_1[2];
  uVar3 = (lVar5 - lVar1) + 0x10;
  if (uVar6 < uVar3) {
    uVar6 = uVar3;
  }
  if (uVar6 == 0) {
    free();
  }
  else {
    lVar4 = realloc(lVar1,uVar6);
  }
  param_1[2] = lVar4;
  param_1[3] = lVar4 + (lVar5 - lVar1);
  param_1[4] = lVar4 + uVar6;
  return;
}

