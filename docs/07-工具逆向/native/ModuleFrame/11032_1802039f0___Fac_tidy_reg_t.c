
/* Library Function - Single Match
    public: __cdecl std::_Fac_tidy_reg_t::~_Fac_tidy_reg_t(void) __ptr64
   
   Library: Visual Studio 2012 Release */

void __thiscall std::_Fac_tidy_reg_t::~_Fac_tidy_reg_t(_Fac_tidy_reg_t *this)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  while (puVar1 = DAT_1802b1a08, DAT_1802b1a08 != (undefined8 *)0x0) {
    puVar2 = DAT_1802b1a08 + 1;
    DAT_1802b1a08 = (undefined8 *)*DAT_1802b1a08;
    puVar2 = (undefined8 *)(**(code **)(*(longlong *)*puVar2 + 0x10))();
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
    operator_delete(puVar1);
  }
  return;
}

