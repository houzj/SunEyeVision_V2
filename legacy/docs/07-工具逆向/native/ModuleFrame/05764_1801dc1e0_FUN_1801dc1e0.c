
undefined8 *
FUN_1801dc1e0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  cVar1 = FUN_1801dc3a0(0);
  puVar2 = (undefined8 *)
           FUN_1801a49f0(param_1,&google::protobuf::RepeatedField<unsigned___int64>::
                                  RTTI_Type_Descriptor,0x10,param_4,uVar4);
  if (puVar2 == (undefined8 *)0x0) {
    puVar2 = (undefined8 *)0x0;
  }
  else {
    *puVar2 = 0;
    puVar2[1] = 0;
    if (param_1 != 0) {
      plVar3 = (longlong *)FUN_18000f3a0(param_1,8);
      puVar2[1] = plVar3;
      *plVar3 = param_1;
    }
  }
  if (cVar1 == '\0') {
    FUN_1801a4990(param_1,puVar2,FUN_1801dc820);
  }
  return puVar2;
}

