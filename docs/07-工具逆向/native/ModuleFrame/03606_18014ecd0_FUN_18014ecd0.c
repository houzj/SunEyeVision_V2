
/* WARNING: Removing unreachable block (ram,0x00018014ed56) */

void FUN_18014ecd0(longlong *param_1,short *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  char *local_res18;
  short *local_60;
  ulonglong local_58;
  undefined **local_50 [3];
  undefined **local_38 [4];
  
  if (param_2 != (short *)0x0) {
    if (*param_2 == 0) {
      uVar5 = 0;
    }
    else {
      uVar5 = 0xffffffffffffffff;
      do {
        uVar5 = uVar5 + 1;
      } while (param_2[uVar5] != 0);
    }
    lVar3 = param_1[2];
    if (lVar3 == 0) {
      puVar4 = (undefined8 *)*param_1;
      lVar3 = puVar4[2];
      uVar1 = lVar3 + uVar5;
      if ((ulonglong)puVar4[3] < uVar1) {
        (**(code **)*puVar4)(puVar4,uVar1);
      }
      puVar4[2] = uVar1;
      memmove((void *)(puVar4[1] + lVar3 * 2),param_2,((longlong)(uVar5 * 2) >> 1) * 2);
    }
    else {
      uVar2 = *(uint *)(lVar3 + 0xc);
      local_58 = uVar5;
      if ((-1 < (int)uVar2) && (uVar2 < uVar5)) {
        local_58 = (ulonglong)uVar2;
      }
      local_60 = param_2;
      FUN_18014ef40(param_1,lVar3,&local_60,param_4,0xfffffffffffffffe);
    }
    return;
  }
  local_res18 = "string pointer is null";
  std::exception::exception((exception *)local_50,&local_res18);
  local_50[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_38,(exception *)local_50);
  local_38[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_38,(ThrowInfo *)&DAT_1802a03a0);
}

