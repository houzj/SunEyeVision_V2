
void FUN_18009f320(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x18);
  if (puVar1 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar1 + 1) = 1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 1;
    *puVar1 = std::
              _Ref_count<std::list<std::shared_ptr<CSingleInputSubRecord>,std::allocator<std::shared_ptr<CSingleInputSubRecord>_>_>_>
              ::vftable;
    puVar1[2] = param_2;
  }
  FUN_180015c40(param_1,param_2,puVar1,param_4,uVar2);
  return;
}

