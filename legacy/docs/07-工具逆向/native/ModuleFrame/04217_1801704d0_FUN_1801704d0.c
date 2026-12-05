
void FUN_1801704d0(longlong *param_1,longlong param_2,longlong param_3)

{
  code *pcVar1;
  void *pvVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  undefined1 local_res18;
  undefined1 local_18 [16];
  
  if (param_2 != param_3) {
    uVar4 = param_3 - param_2 >> 3;
    uVar5 = param_1[2] - *param_1 >> 5;
    if (uVar5 < uVar4) {
      if (0x7ffffffffffffff - (uVar5 >> 1) < uVar5) {
        uVar5 = 0;
      }
      else {
        uVar5 = uVar5 + (uVar5 >> 1);
      }
      if (uVar5 < uVar4) {
        uVar5 = uVar4;
      }
      FUN_18008d790(param_1);
      *param_1 = 0;
      param_1[1] = 0;
      param_1[2] = 0;
      if (uVar5 != 0) {
        if (0x7ffffffffffffff < uVar5) {
          std::_Xlength_error("vector<T> too long");
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        pvVar2 = operator_new(uVar5 * 0x20);
        if (pvVar2 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        *param_1 = (longlong)pvVar2;
        param_1[1] = (longlong)pvVar2;
        param_1[2] = (longlong)((longlong)pvVar2 + uVar5 * 0x20);
      }
    }
    local_res18 = (undefined1)param_3;
    lVar3 = FUN_180174420(param_2,param_3,*param_1,local_18,local_res18);
    param_1[1] = lVar3;
  }
  return;
}

