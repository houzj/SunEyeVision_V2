
void FUN_1801039f0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  *param_1 = tinyxml2::XMLElement::vftable;
  lVar1 = param_1[0xe];
  while (lVar1 != 0) {
    puVar2 = (undefined8 *)param_1[0xe];
    lVar1 = puVar2[8];
    if (puVar2 != (undefined8 *)0x0) {
      plVar3 = (longlong *)puVar2[9];
      (**(code **)*puVar2)(puVar2,0,param_3,param_4,uVar4);
      (**(code **)(*plVar3 + 0x18))(plVar3);
    }
    param_1[0xe] = lVar1;
  }
  FUN_180102990(param_1);
  return;
}

