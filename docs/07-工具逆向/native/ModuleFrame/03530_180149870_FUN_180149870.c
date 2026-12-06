
/* WARNING: Removing unreachable block (ram,0x00018014999f) */

void FUN_180149870(longlong *param_1,short *param_2,short *param_3,undefined8 param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  short *psVar6;
  short *_Src;
  void *_Dst;
  char *local_res18;
  void *local_res20;
  undefined8 uVar7;
  undefined **local_80 [3];
  undefined **local_68 [5];
  
  uVar7 = 0xfffffffffffffffe;
  _Src = param_2;
  while( true ) {
    while( true ) {
      if (param_2 == param_3) {
        FUN_1801499d0(*param_1,_Src,param_3,param_4,uVar7);
        return;
      }
      if (*param_2 == 0x7d) break;
      param_2 = param_2 + 1;
    }
    psVar6 = param_2 + 1;
    if ((psVar6 == param_3) || (*psVar6 != 0x7d)) break;
    lVar2 = *param_1;
    lVar5 = (longlong)psVar6 - (longlong)_Src >> 1;
    puVar3 = *(undefined8 **)(lVar2 + 0x18);
    lVar4 = puVar3[2];
    uVar1 = lVar4 + lVar5;
    if ((ulonglong)puVar3[3] < uVar1) {
      (**(code **)*puVar3)(puVar3,uVar1);
    }
    puVar3[2] = uVar1;
    _Dst = (void *)(puVar3[1] + lVar4 * 2);
    if (lVar5 != 0) {
      memmove(_Dst,_Src,lVar5 * 2);
      _Dst = (void *)((longlong)_Dst + lVar5 * 2);
    }
    *(undefined8 **)(lVar2 + 0x18) = puVar3;
    param_2 = param_2 + 2;
    local_res20 = _Dst;
    _Src = param_2;
  }
  local_res18 = "unmatched \'}\' in format string";
  std::exception::exception((exception *)local_80,&local_res18);
  local_80[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_68,(exception *)local_80);
  local_68[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_68,(ThrowInfo *)&DAT_1802a03a0);
}

