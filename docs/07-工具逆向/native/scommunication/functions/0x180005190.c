// rea decompile_all
// name: CHKR_FactoryCommunicationNanomsg::HKR_CreateCommunicaton
// address: 0x180005190
// body: available
// range: 0x180005190-0x180005301 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual class CHKR_CommunicationBase * __ptr64 __cdecl
   CHKR_FactoryCommunicationNanomsg::HKR_CreateCommunicaton(int) __ptr64 */

CHKR_CommunicationBase * __thiscall
CHKR_FactoryCommunicationNanomsg::HKR_CreateCommunicaton
          (CHKR_FactoryCommunicationNanomsg *this,int param_1)

{
  CHKR_CommunicationNanomsgPair *this_00;
  CHKR_CommunicationNanomsgRep *this_01;
  CHKR_CommunicationNanomsgReq *this_02;
  CHKR_CommunicationNanomsgPub *this_03;
  CHKR_CommunicationNanomsgSub *this_04;
  CHKR_CommunicationNanomsgBus *this_05;
  CHKR_CommunicationNanomsgSurveyor *this_06;
  CHKR_CommunicationNanomsgRespondent *this_07;
  CHKR_CommunicationBase *pCVar1;
  
                    /* 0x5190  231
                       ?HKR_CreateCommunicaton@CHKR_FactoryCommunicationNanomsg@@UEAAPEAVCHKR_CommunicationBase@@H@Z
                        */
  switch(param_1) {
  case 0x14:
    this_00 = (CHKR_CommunicationNanomsgPair *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_00 != (CHKR_CommunicationNanomsgPair *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgPair::CHKR_CommunicationNanomsgPair(this_00);
    }
    break;
  case 0x15:
    this_01 = (CHKR_CommunicationNanomsgRep *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_01 != (CHKR_CommunicationNanomsgRep *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgRep::CHKR_CommunicationNanomsgRep(this_01);
    }
    break;
  case 0x16:
    this_02 = (CHKR_CommunicationNanomsgReq *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_02 != (CHKR_CommunicationNanomsgReq *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgReq::CHKR_CommunicationNanomsgReq(this_02);
    }
    break;
  case 0x17:
    this_03 = (CHKR_CommunicationNanomsgPub *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_03 != (CHKR_CommunicationNanomsgPub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgPub::CHKR_CommunicationNanomsgPub(this_03);
    }
    break;
  case 0x18:
    this_04 = (CHKR_CommunicationNanomsgSub *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_04 != (CHKR_CommunicationNanomsgSub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgSub::CHKR_CommunicationNanomsgSub(this_04);
    }
    break;
  case 0x19:
    this_05 = (CHKR_CommunicationNanomsgBus *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_05 != (CHKR_CommunicationNanomsgBus *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgBus::CHKR_CommunicationNanomsgBus(this_05);
    }
    break;
  case 0x1a:
    this_06 = (CHKR_CommunicationNanomsgSurveyor *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_06 != (CHKR_CommunicationNanomsgSurveyor *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgSurveyor::CHKR_CommunicationNanomsgSurveyor(this_06);
    }
    break;
  case 0x1b:
    this_07 = (CHKR_CommunicationNanomsgRespondent *)FUN_18000cd1c(0x18);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_07 != (CHKR_CommunicationNanomsgRespondent *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationNanomsgRespondent::CHKR_CommunicationNanomsgRespondent(this_07);
    }
    break;
  default:
    pCVar1 = (CHKR_CommunicationBase *)0x0;
  }
  return pCVar1;
}

