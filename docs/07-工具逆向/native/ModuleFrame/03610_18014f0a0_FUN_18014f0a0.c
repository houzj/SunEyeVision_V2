
/* WARNING: Removing unreachable block (ram,0x00018014f140) */

longlong * FUN_18014f0a0(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4)

{
  ulonglong uVar1;
  char cVar2;
  uint uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong lVar6;
  char *local_res20;
  undefined8 local_80;
  ulonglong local_78;
  undefined **local_68;
  ulonglong uStack_60;
  undefined **local_48 [4];
  
  if (param_1[2] == 0) {
    local_68 = (undefined **)*param_3;
    lVar6 = param_3[1];
    puVar4 = (undefined8 *)*param_1;
    lVar5 = puVar4[2];
    uVar1 = lVar6 + lVar5;
    uStack_60 = lVar6;
    if ((ulonglong)puVar4[3] < uVar1) {
      (**(code **)*puVar4)(puVar4,uVar1,param_3,param_4,0xfffffffffffffffe);
    }
    puVar4[2] = uVar1;
    memmove((void *)(puVar4[1] + lVar5 * 2),local_68,(lVar6 * 2 >> 1) * 2);
  }
  else {
    cVar2 = *(char *)(param_1[2] + 0x11);
    if ((cVar2 != '\0') && (cVar2 != 's')) {
      local_res20 = "invalid type specifier";
      std::exception::exception((exception *)&local_68,&local_res20);
      local_68 = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_48,(exception *)&local_68);
      local_48[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_48,(ThrowInfo *)&DAT_1802a03a0);
    }
    local_80 = *param_3;
    uStack_60 = param_3[1];
    uVar3 = *(uint *)(param_1[2] + 0xc);
    local_78 = uStack_60;
    if ((-1 < (int)uVar3) && (uVar3 < uStack_60)) {
      local_78 = (ulonglong)uVar3;
    }
    local_68 = (undefined **)local_80;
    FUN_18014ef40(param_1,param_1[2],&local_80);
  }
  *param_2 = *param_1;
  return param_2;
}

