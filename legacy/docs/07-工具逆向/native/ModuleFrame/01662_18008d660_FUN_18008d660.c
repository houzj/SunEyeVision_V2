
longlong FUN_18008d660(longlong *param_1)

{
  code *pcVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = param_1[2] - param_1[1];
  if (lVar3 / 0x104 + (lVar3 >> 0x3f) != lVar3 >> 0x3f) {
    return lVar3 * 0xfc0fc0fc0fc0fc1;
  }
  lVar3 = (param_1[1] - *param_1) / 0x104;
  if (lVar3 == 0xfc0fc0fc0fc0fc) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    lVar3 = (*pcVar1)();
    return lVar3;
  }
  uVar2 = FUN_18008da60(param_1,lVar3 + 1);
  lVar3 = FUN_18008dac0(param_1,uVar2);
  return lVar3;
}

