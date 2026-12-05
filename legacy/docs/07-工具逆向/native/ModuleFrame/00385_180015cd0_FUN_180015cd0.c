
/* WARNING: Removing unreachable block (ram,0x000180015e14) */

void FUN_180015cd0(longlong *param_1,void *param_2,char *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  void *pvVar5;
  size_t sVar6;
  char *pcVar7;
  void *_Dst;
  char *local_res18;
  void *local_res20;
  undefined **local_80 [3];
  undefined **local_68 [5];
  
  pvVar5 = memchr(param_2,0x7d,(longlong)param_3 - (longlong)param_2);
  while( true ) {
    if (pvVar5 == (void *)0x0) {
      lVar2 = *param_1;
      sVar6 = (longlong)param_3 - (longlong)param_2;
      puVar3 = *(undefined8 **)(lVar2 + 0x18);
      lVar4 = puVar3[2];
      uVar1 = lVar4 + sVar6;
      if ((ulonglong)puVar3[3] < uVar1) {
        (**(code **)*puVar3)(puVar3,uVar1);
      }
      puVar3[2] = uVar1;
      if (sVar6 != 0) {
        memmove((void *)(puVar3[1] + lVar4),param_2,sVar6);
      }
      *(undefined8 **)(lVar2 + 0x18) = puVar3;
      return;
    }
    pcVar7 = (char *)((longlong)pvVar5 + 1);
    if ((pcVar7 == param_3) || (*pcVar7 != '}')) break;
    lVar2 = *param_1;
    sVar6 = (longlong)pcVar7 - (longlong)param_2;
    puVar3 = *(undefined8 **)(lVar2 + 0x18);
    lVar4 = puVar3[2];
    uVar1 = lVar4 + sVar6;
    if ((ulonglong)puVar3[3] < uVar1) {
      (**(code **)*puVar3)(puVar3,uVar1);
    }
    puVar3[2] = uVar1;
    _Dst = (void *)(puVar3[1] + lVar4);
    if (sVar6 != 0) {
      memmove(_Dst,param_2,sVar6);
      _Dst = (void *)((longlong)_Dst + sVar6);
    }
    *(undefined8 **)(lVar2 + 0x18) = puVar3;
    param_2 = (void *)((longlong)pvVar5 + 2);
    local_res20 = _Dst;
    pvVar5 = memchr(param_2,0x7d,(longlong)param_3 - (longlong)param_2);
  }
  local_res18 = "unmatched \'}\' in format string";
  std::exception::exception((exception *)local_80,&local_res18);
  local_80[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_68,(exception *)local_80);
  local_68[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_68,(ThrowInfo *)&DAT_1802a03a0);
}

