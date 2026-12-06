
void FUN_1806c22c0(longlong *param_1,longlong param_2,longlong param_3)

{
  code *pcVar1;
  longlong lVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined1 uStackX_18;
  undefined1 auStack_18 [16];
  
  if (param_2 != param_3) {
    uVar3 = param_3 - param_2 >> 3;
    uVar4 = param_1[2] - *param_1 >> 5;
    if (uVar4 < uVar3) {
      if (0x7ffffffffffffff - (uVar4 >> 1) < uVar4) {
        uVar4 = 0;
      }
      else {
        uVar4 = uVar4 + (uVar4 >> 1);
      }
      if (uVar4 < uVar3) {
        uVar4 = uVar3;
      }
      FUN_18059f930(param_1);
      *param_1 = 0;
      param_1[1] = 0;
      param_1[2] = 0;
      if (uVar4 != 0) {
        if (0x7ffffffffffffff < uVar4) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        lVar2 = func_0x000180745d1e(uVar4 * 0x20);
        if (lVar2 == 0) {
          __Xbad_alloc_std__YAXXZ();
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        *param_1 = lVar2;
        param_1[1] = lVar2;
        param_1[2] = lVar2 + uVar4 * 0x20;
      }
    }
    uStackX_18 = (undefined1)param_3;
    lVar2 = FUN_1806c6670(param_2,param_3,*param_1,auStack_18,uStackX_18);
    param_1[1] = lVar2;
  }
  return;
}

