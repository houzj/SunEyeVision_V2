
void FUN_180071e70(longlong param_1,longlong param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong extraout_RAX;
  longlong lVar2;
  
  for (; param_3 != param_4; param_3 = (undefined8 *)*param_3) {
    lVar1 = FUN_18001f260();
    lVar2 = *(longlong *)(param_1 + 8);
    if (lVar2 == 0x7fffffffffffffe) {
      std::_Xlength_error("list<T> too long");
      lVar2 = extraout_RAX;
    }
    *(longlong *)(param_1 + 8) = lVar2 + 1;
    *(longlong *)(param_2 + 8) = lVar1;
    **(longlong **)(lVar1 + 8) = lVar1;
  }
  return;
}

