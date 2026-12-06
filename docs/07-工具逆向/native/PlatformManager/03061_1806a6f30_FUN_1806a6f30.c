
longlong * FUN_1806a6f30(longlong *param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *param_1 = (longlong)&UNK_1807ebe28;
  __0__basic_ios__WU__char_traits__W_std___std__IEAA_XZ(param_1 + 0x16);
  plVar1 = param_1 + 2;
  __0__basic_istream__WU__char_traits__W_std___std__QEAA_PEAV__basic_streambuf__WU__char_traits__W_std___1__N_Z
            (param_1,plVar1,0,0,uVar3);
  *(undefined **)((longlong)*(int *)(*param_1 + 4) + (longlong)param_1) = &UNK_1807ebe38;
  *(int *)((longlong)*(int *)(*param_1 + 4) + -4 + (longlong)param_1) =
       *(int *)(*param_1 + 4) + -0xb0;
  __0__basic_streambuf__WU__char_traits__W_std___std__IEAA_XZ(plVar1);
  *plVar1 = (longlong)&UNK_1807ebdb0;
  *(undefined1 *)(param_1 + 0x13) = 0;
  *(undefined1 *)((longlong)param_1 + 0x92) = 0;
  __Init___basic_streambuf__WU__char_traits__W_std___std__IEAAXXZ(plVar1);
  param_1[0x14] = 0;
  *(undefined4 *)((longlong)param_1 + 0x94) = uRam00000001809768f0;
  param_1[0x11] = 0;
  lVar2 = FUN_1806a7dd0(plVar1,param_2);
  if (lVar2 == 0) {
    _setstate___basic_ios__WU__char_traits__W_std___std__QEAAXH_N_Z
              ((longlong)*(int *)(*param_1 + 4) + (longlong)param_1,2);
  }
  return param_1;
}

