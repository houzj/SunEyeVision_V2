
void FUN_18008df70(undefined8 *param_1,longlong param_2,longlong param_3)

{
  code *pcVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  void *pvVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  
  if (param_2 != param_3) {
    uVar2 = (param_3 - param_2) / 0x104;
    pvVar4 = (void *)*param_1;
    uVar3 = (param_1[2] - (longlong)pvVar4) / 0x104;
    if (uVar3 < uVar2) {
      uVar6 = 0;
      if (uVar3 <= 0xfc0fc0fc0fc0fc - (uVar3 >> 1)) {
        uVar6 = uVar3 + (uVar3 >> 1);
      }
      if (uVar6 < uVar2) {
        uVar6 = uVar2;
      }
      if (pvVar4 != (void *)0x0) {
        operator_delete(pvVar4);
        *param_1 = 0;
        param_1[1] = 0;
        param_1[2] = 0;
      }
      *param_1 = 0;
      param_1[1] = 0;
      param_1[2] = 0;
      if (uVar6 != 0) {
        if (0xfc0fc0fc0fc0fc < uVar6) {
          std::_Xlength_error("vector<T> too long");
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        pvVar4 = operator_new(uVar6 * 0x104);
        if (pvVar4 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        *param_1 = pvVar4;
        param_1[1] = pvVar4;
        param_1[2] = (void *)((longlong)pvVar4 + uVar6 * 0x104);
      }
    }
    uVar5 = FUN_18008e200(param_2,param_3,*param_1);
    param_1[1] = uVar5;
  }
  return;
}

