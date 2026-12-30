export type TransactionType = 'Deposit' | 'Purchase' | 'GiftCardPurchase' | 'Payout';

export type GiftCardStatus = 'Valid' | 'Redeemed' | 'Expired';

export interface TransactionDto {
  type: TransactionType;
  name: string | null;
  amount: number;
  occurredAt: string;
  isReversed: boolean;
  reversedAt: string | null;
  giftCardId: string | null;
  statementId: string | null;
  statementYear: number | null;
  statementMonth: number | null;
}

export interface WalletDto {
  balance: number;
  transactions: TransactionDto[];
}

export interface TouristBalanceDto {
  touristId: string;
  username: string;
  balance: number;
}

export interface DepositDto {
  amount: number;
}

export interface TouristDepositDto {
  id: string;
  amount: number;
  occurredAt: string;
  isReversed: boolean;
  reversedAt: string | null;
}

export interface TouristDepositsDto {
  username: string;
  balance: number;
  deposits: TouristDepositDto[];
}

export interface ProductDto {
  name: string;
  price: number;
  discountedPrice: number | null;
  discountPercentage: number | null;
}

export interface OrderItemDto {
  entityId: string;
  name: string;
  price: number;
  discountedPrice: number | null;
  discountPercentage: number | null;
  basePrice: number | null;
  ownedDeduction: number | null;
}

export interface ShoppingCartDto {
  items: OrderItemDto[];
  total: number;
}

export interface CheckoutBenefitsDto {
  couponCode: string | null;
  giftCardId: string | null;
  shownTotal: number;
}

export interface CheckoutPreviewDto {
  cartTotal: number;
  couponId: string | null;
  couponCode: string | null;
  couponDiscount: number;
  giftCardId: string | null;
  giftCardDiscount: number;
  total: number;
  couponMessage: string | null;
  giftCardMessage: string | null;
}

export interface PurchaseDto {
  id: string;
  total: number;
  couponId: string | null;
  couponDiscount: number;
  giftCardId: string | null;
  giftCardDiscount: number;
  purchasedAt: string;
}

export interface AddToCartDto {
  entityId: string;
}

export interface PurchasedTourDto {
  entityId: string;
  name: string;
  purchasedAt: string;
}

export interface PurchasedBundleDto {
  bundleId: string;
  name: string;
  products: BundleProductDto[];
  paidPrice: number;
  purchasedAt: string;
}

export interface MyProductDto {
  productId: string;
  name: string;
}

export interface CreateCouponDto {
  discountPercentage: number;
  expiresAt: string;
  productId: string | null;
}

export interface CreatedCouponDto {
  id: string;
}

export interface CouponDto {
  id: string;
  code: string;
  discountPercentage: number;
  expiresAt: string;
  productId: string | null;
}

export interface PurchaseGiftCardDto {
  recipientUsername: string;
  amount: number;
  message: string;
}

export interface GiftCardDto {
  id: string;
  otherPartyUsername: string | null;
  amount: number;
  message: string;
  createdAt: string;
  expiresAt: string;
  status: GiftCardStatus;
}

export type DiscountState = 'Scheduled' | 'Active' | 'Ended';

export interface DiscountProductDto {
  productId: string;
  name: string;
}

export interface DiscountDto {
  id: string;
  products: DiscountProductDto[];
  percentage: number;
  startDate: string;
  endDate: string;
  state: DiscountState;
}

export interface DiscountableProductDto {
  productId: string;
  name: string;
  price: number;
}

export interface SaveDiscountDto {
  productIds: string[];
  percentage: number;
  startDate: string;
  endDate: string;
}

export interface CreatedDiscountDto {
  id: string;
}

export type BundleStatus = 'Draft' | 'Published' | 'Archived';

export interface BundleProductDto {
  productId: string;
  name: string;
}

export interface BundleDto {
  id: string;
  name: string;
  price: number;
  status: BundleStatus;
  products: BundleProductDto[];
  currentProductPriceSum: number | null;
  isPriceNoLongerBelowSum: boolean | null;
}

export interface BundleableProductDto {
  productId: string;
  name: string;
  price: number;
}

export interface SaveBundleDto {
  name: string;
  price: number;
  productIds: string[];
}

export interface CreatedBundleDto {
  id: string;
}

export interface DiscountProductResultDto {
  productId: string;
  name: string;
  salesBefore: number;
  daysBefore: number;
  salesDuring: number;
  daysDuring: number;
  isBeforeShorter: boolean;
}

export interface DiscountResultsDto {
  percentage: number;
  startDate: string;
  endDate: string;
  endedEarly: boolean;
  products: DiscountProductResultDto[];
  totalSalesBefore: number;
  totalSalesDuring: number;
  isIncomplete: boolean;
}

export type BundleSortOrder = 'PriceAscending' | 'PriceDescending';

export interface BundleSearchCriteriaDto {
  name: string | null;
  latitude: number | null;
  longitude: number | null;
  radiusKm: number | null;
  sort: BundleSortOrder;
}

export interface OfferedBundleDto {
  id: string;
  name: string;
  price: number;
  products: BundleProductDto[];
}

export interface CommissionDto {
  rate: number;
  effectiveFrom: string | null;
}

export interface ChangeCommissionDto {
  rate: number;
}

export type EarningsStatementStatus = 'Calculated' | 'Requested' | 'Paid' | 'Rejected';

export interface StatementSummaryDto {
  id: string;
  year: number;
  month: number;
  total: number;
  status: EarningsStatementStatus;
}

export interface EarningEntryDto {
  id: string;
  purchaseId: string;
  productId: string;
  productName: string;
  bundleId: string | null;
  fullPrice: number;
  paidPrice: number;
  discountId: string | null;
  couponId: string | null;
  commission: number;
  authorShare: number;
  platformShare: number;
  purchasedAt: string;
}

export interface StatementDto {
  id: string;
  year: number;
  month: number;
  total: number;
  status: EarningsStatementStatus;
  rejectionReason: string | null;
  entries: EarningEntryDto[];
}

export interface DiscountEffectDto {
  discountId: string;
  percentage: number;
  startDate: string;
  endDate: string;
  authorShareReduction: number;
  salesCount: number;
}

export interface CouponEffectDto {
  couponId: string;
  code: string;
  authorShareReduction: number;
  salesCount: number;
}

export interface SalesChannelDto {
  salesCount: number;
  earnings: number;
}

export interface DailyEarningsDto {
  date: string;
  earnings: number;
}

export interface SalesOverviewDto {
  from: string;
  to: string;
  earningsBeforeReductions: number;
  earningsAfterReductions: number;
  discounts: DiscountEffectDto[];
  coupons: CouponEffectDto[];
  singleSales: SalesChannelDto;
  bundleSales: SalesChannelDto;
  averagePurchaseAmount: number;
  dailyEarnings: DailyEarningsDto[];
}

export interface PendingPayoutDto {
  statementId: string;
  authorId: string;
  authorUsername: string | null;
  year: number;
  month: number;
  total: number;
}

export interface PayoutStatementDto {
  id: string;
  year: number;
  month: number;
  total: number;
  status: EarningsStatementStatus;
  paidAt: string | null;
  rejectionReason: string | null;
  entries: EarningEntryDto[];
}

export interface RejectPayoutDto {
  reason: string;
}

export interface ProductUsageDto {
  productId: string;
  name: string;
  price: number;
  buyerCount: number;
  startedPercentage: number;
  completedPercentage: number;
  averageRating: number | null;
}

export interface BundleUsageDto {
  bundleId: string;
  name: string;
  buyerCount: number;
  completedAllCount: number;
  completedSomeCount: number;
  completedNoneCount: number;
}

export interface HighlightedProductDto {
  productId: string;
  name: string;
  buyerCount: number;
  notStartedPercentage: number;
}

export interface UsageOverviewDto {
  products: ProductUsageDto[];
  bundles: BundleUsageDto[];
  highlightedProducts: HighlightedProductDto[];
}
