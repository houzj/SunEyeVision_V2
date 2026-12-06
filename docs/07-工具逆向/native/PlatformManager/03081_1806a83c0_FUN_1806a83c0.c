
longlong * FUN_1806a83c0(longlong *param_1,undefined8 *param_2,short param_3)

{
  longlong *plVar1;
  bool bVar2;
  char cVar3;
  short sVar4;
  undefined8 *puVar5;
  uint uVar6;
  
  uVar6 = 0;
  bVar2 = false;
  plVar1 = *(longlong **)((longlong)*(int *)(*param_1 + 4) + 0x48 + (longlong)param_1);
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 8))();
  }
  cVar3 = __Ipfx___basic_istream__WU__char_traits__W_std___std__QEAA_N_N_Z(param_1,1);
  if (cVar3 != '\0') {
    param_2[2] = 0;
    puVar5 = param_2;
    if (7 < (ulonglong)param_2[3]) {
      puVar5 = (undefined8 *)*param_2;
    }
    *(undefined2 *)puVar5 = 0;
    sVar4 = _sgetc___basic_streambuf__WU__char_traits__W_std___std__QEAAGXZ
                      (*(undefined8 *)((longlong)*(int *)(*param_1 + 4) + 0x48 + (longlong)param_1))
    ;
    while (sVar4 != -1) {
      if (sVar4 == param_3) {
        bVar2 = true;
        _sbumpc___basic_streambuf__WU__char_traits__W_std___std__QEAAGXZ
                  (*(undefined8 *)((longlong)*(int *)(*param_1 + 4) + 0x48 + (longlong)param_1));
        uVar6 = 0;
        goto code_r0x0001806a84aa;
      }
      if (0x7ffffffffffffffd < (ulonglong)param_2[2]) {
        uVar6 = 2;
        goto code_r0x0001806a84aa;
      }
      FUN_1806a7cd0(param_2);
      bVar2 = true;
      sVar4 = _snextc___basic_streambuf__WU__char_traits__W_std___std__QEAAGXZ
                        (*(undefined8 *)
                          ((longlong)*(int *)(*param_1 + 4) + 0x48 + (longlong)param_1));
    }
    uVar6 = 1;
code_r0x0001806a84aa:
    if (bVar2) goto code_r0x0001806a84f5;
  }
  uVar6 = uVar6 | 2;
code_r0x0001806a84f5:
  _setstate___basic_ios__WU__char_traits__W_std___std__QEAAXH_N_Z
            ((longlong)*(int *)(*param_1 + 4) + (longlong)param_1,uVar6,0);
  plVar1 = *(longlong **)((longlong)*(int *)(*param_1 + 4) + 0x48 + (longlong)param_1);
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x10))();
  }
  return param_1;
}

