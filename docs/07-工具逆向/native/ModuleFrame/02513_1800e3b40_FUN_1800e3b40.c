
void FUN_1800e3b40(longlong param_1,undefined4 param_2)

{
  longlong *plVar1;
  char cVar2;
  longlong *plVar3;
  longlong *plVar4;
  int iVar5;
  longlong *plVar6;
  undefined4 local_res10 [2];
  
  local_res10[0] = param_2;
  iVar5 = _Mtx_lock(param_1 + 0x28);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  plVar1 = (longlong *)(param_1 + 8);
  FUN_1800e47f0(plVar1,local_res10);
  FUN_1800e4990(param_1 + 0x18,local_res10);
  plVar6 = *(longlong **)*plVar1;
  if (plVar6 != (longlong *)*plVar1) {
    do {
      FUN_18006ded0(plVar6 + 5,local_res10);
      if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar6[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar3 + 0x19);
          plVar6 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar3 + 0x19);
            plVar6 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar2 = *(char *)(plVar6[1] + 0x19);
          plVar4 = (longlong *)plVar6[1];
          plVar3 = plVar6;
          while ((plVar6 = plVar4, cVar2 == '\0' && (plVar3 == (longlong *)plVar6[2]))) {
            cVar2 = *(char *)(plVar6[1] + 0x19);
            plVar4 = (longlong *)plVar6[1];
            plVar3 = plVar6;
          }
        }
      }
    } while (plVar6 != (longlong *)*plVar1);
  }
  iVar5 = _Mtx_unlock(param_1 + 0x28);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return;
}

