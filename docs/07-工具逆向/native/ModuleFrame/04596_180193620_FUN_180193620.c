
void FUN_180193620(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  code *pcVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  undefined1 local_res8;
  undefined1 local_res10 [8];
  
  lVar1 = param_1[1];
  uVar5 = lVar1 - *param_1 >> 4;
  if (param_2 < uVar5) {
    param_1[1] = (param_2 - uVar5) * 0x10 + lVar1;
  }
  else if (uVar5 < param_2) {
    uVar3 = param_2 - uVar5;
    if ((ulonglong)(param_1[2] - lVar1 >> 4) < uVar3) {
      if (0xfffffffffffffff - uVar5 < uVar3) {
        std::_Xlength_error("vector<T> too long");
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      uVar4 = param_1[2] - *param_1 >> 4;
      if (0xfffffffffffffff - (uVar4 >> 1) < uVar4) {
        uVar4 = 0;
      }
      else {
        uVar4 = uVar4 + (uVar4 >> 1);
      }
      if (uVar4 < uVar5 + uVar3) {
        uVar4 = uVar5 + uVar3;
      }
      FUN_18018f5f0(param_1,uVar4);
    }
    local_res8 = SUB81(param_1,0);
    FUN_1801744b0(param_1[1],param_2 - (param_1[1] - *param_1 >> 4),local_res10,0,local_res8);
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1 >> 4)) * 0x10;
  }
  return;
}

